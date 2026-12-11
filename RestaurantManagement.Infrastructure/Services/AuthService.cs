using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RestaurantManagement.Core.DTOs.Auth;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public AuthService(
            IUnitOfWork unitOfWork,
            IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> RegisterAsync(
            RegisterDto dto,
            CancellationToken cancellationToken = default)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var existingUsers = await _unitOfWork.Users.FindAsync(
                u => u.Email.ToLower() == email);

            if (existingUsers.Any())
            {
                throw new InvalidOperationException(
                    "An account with this email already exists.");
            }

            var customerRole = (await _unitOfWork.Roles.FindAsync(
                r => r.Name == "Customer")).FirstOrDefault();

            if (customerRole == null)
            {
                throw new InvalidOperationException(
                    "Customer role was not found.");
            }

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PasswordHash = HashPassword(dto.Password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var customer = new Customer
            {
                FullName = dto.FullName.Trim(),
                PhoneNumber = dto.PhoneNumber.Trim(),
                Email = email,
                User = user
            };

            user.Customer = customer;

            var userRole = new UserRole
            {
                User = user,
                RoleId = customerRole.Id
            };

            user.UserRoles.Add(userRole);

            await _unitOfWork.Users.AddAsync(user);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return await GenerateAuthResponseAsync(
                user,
                new List<string> { customerRole.Name },
                cancellationToken);
        }

        public async Task<AuthResponseDto> LoginAsync(
            LoginDto dto,
            CancellationToken cancellationToken = default)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var users = await _unitOfWork.Users.FindAsync(
                u => u.Email.ToLower() == email);

            var user = users.FirstOrDefault();

            if (user == null ||
                !VerifyPassword(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "This account is inactive.");
            }

            var userRoles = await _unitOfWork.UserRoles.FindAsync(
                ur => ur.UserId == user.Id);

            var roleIds = userRoles.Select(ur => ur.RoleId).ToList();

            var roles = await _unitOfWork.Roles.FindAsync(
                r => roleIds.Contains(r.Id));

            return await GenerateAuthResponseAsync(
                user,
                roles.Select(r => r.Name).ToList(),
                cancellationToken);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(
            RefreshTokenRequestDto dto,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            {
                throw new UnauthorizedAccessException(
                    "Refresh token is required.");
            }

            var tokenHash = HashRefreshToken(dto.RefreshToken);

            var tokens = await _unitOfWork.RefreshTokens.FindAsync(
                rt => rt.TokenHash == tokenHash);

            var oldToken = tokens.FirstOrDefault();

            if (oldToken == null ||
                oldToken.IsRevoked ||
                oldToken.IsExpired)
            {
                throw new UnauthorizedAccessException(
                    "Invalid, expired, or revoked refresh token.");
            }

            var users = await _unitOfWork.Users.FindAsync(
                u => u.Id == oldToken.UserId);

            var user = users.FirstOrDefault();

            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "User not found or inactive.");
            }

            // Revoke the old refresh token
            oldToken.RevokedAt = DateTime.UtcNow;

            _unitOfWork.RefreshTokens.Update(oldToken);

            // Get current user roles
            var userRoles = await _unitOfWork.UserRoles.FindAsync(
                ur => ur.UserId == user.Id);

            var roleIds = userRoles.Select(ur => ur.RoleId).ToList();

            var roles = await _unitOfWork.Roles.FindAsync(
                r => roleIds.Contains(r.Id));

            // Generate a new access token and refresh token
            return await GenerateAuthResponseAsync(
                user,
                roles.Select(r => r.Name).ToList(),
                cancellationToken);
        }

        private async Task<AuthResponseDto> GenerateAuthResponseAsync(
            User user,
            List<string> roles,
            CancellationToken cancellationToken)
        {
            var jwtSection = _configuration.GetSection("Jwt");

            var key = jwtSection["Key"]
                ?? throw new InvalidOperationException(
                    "JWT Key is missing.");

            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];

            var duration = int.Parse(
                jwtSection["DurationInMinutes"] ?? "60");

            var refreshDuration = int.Parse(
                jwtSection["RefreshTokenDurationInDays"] ?? "7");

            if (refreshDuration <= 0 || duration <= 0)
            {
                throw new InvalidOperationException(
                    "Token durations must be greater than zero.");
            }

            var now = DateTime.UtcNow;

            var expiresAt = now.AddMinutes(duration);

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.FullName),

                new Claim(
                    ClaimTypes.Email,
                    user.Email)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: credentials);

            // Generate cryptographically secure refresh token
            var refreshToken = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(64));

            var refreshTokenExpiresAt =
                now.AddDays(refreshDuration);

            // Store only its SHA256 hash
            var refreshTokenEntity = new RefreshToken
            {
                TokenHash = HashRefreshToken(refreshToken),
                UserId = user.Id,
                CreatedAt = now,
                ExpiresAt = refreshTokenExpiresAt
            };

            await _unitOfWork.RefreshTokens.AddAsync(
                refreshTokenEntity);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,

                Token = new JwtSecurityTokenHandler()
                    .WriteToken(token),

                ExpiresAt = expiresAt,

                RefreshToken = refreshToken,

                RefreshTokenExpiresAt = refreshTokenExpiresAt,

                Roles = roles
            };
        }

        private static string HashRefreshToken(string token)
        {
            var bytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(token));

            return Convert.ToHexString(bytes);
        }

        private static string HashPassword(string password)
        {
            const int iterations = 100000;
            const int saltSize = 16;
            const int keySize = 32;

            byte[] salt = RandomNumberGenerator.GetBytes(saltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                keySize);

            return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        private static bool VerifyPassword(
            string password,
            string storedHash)
        {
            var parts = storedHash.Split('.');

            if (parts.Length != 3 ||
                !int.TryParse(parts[0], out int iterations))
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(parts[1]);

                byte[] expectedHash =
                    Convert.FromBase64String(parts[2]);

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expectedHash.Length);

                return CryptographicOperations.FixedTimeEquals(
                    actualHash,
                    expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
