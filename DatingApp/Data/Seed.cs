using System.Text.Json;
using DatingApp.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DatingApp.Data
{
    public class Seed
    {
        public static async Task SeedUsers(UserManager<AppUser> userManager,
             RoleManager<AppRole> roleManager)
        {
            if (await userManager.Users.AnyAsync()) return;

            var userData = await File.ReadAllTextAsync(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "UserSeedData.json"));
            var users = JsonSerializer.Deserialize<List<AppUser>>(userData);

            if (users == null) return;

            var roles = new List<AppRole>
            {
                new AppRole{Name = "Member"},
                new AppRole{Name = "Admin"},
                new AppRole{Name = "Moderator"},
            };


            foreach (var role in roles)
            {
                await roleManager.CreateAsync(role);
            }

            foreach (var user in users)
            {
                user.UserName = user.UserName.ToLower();
                await userManager.CreateAsync(user, "Pa$$w0rd");
                await userManager.AddToRoleAsync(user, "Member");
            }

            var admin = new AppUser
            {
                UserName = "admin"
            };

            await userManager.CreateAsync(admin, "Pa$$w0rd");
            await userManager.AddToRolesAsync(admin, new[] { "Admin", "Moderator" });
        }
    }
}












//using DatingApp.Entities;
//using Microsoft.EntityFrameworkCore;
//using System.Security.Cryptography;
//using System.Text;

//namespace DatingApp.Data
//{
//    public class SeedUsersMiddleware
//    {
//        private readonly RequestDelegate _next;
//        private readonly IServiceProvider _serviceProvider;

//        public SeedUsersMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
//        {
//            _next = next;
//            _serviceProvider = serviceProvider;
//        }

//        public async Task InvokeAsync(HttpContext context)
//        {
//            using (var scope = _serviceProvider.CreateScope())
//            {
//                var dbContext = scope.ServiceProvider.GetRequiredService<DataContext>();
//                var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedUsersMiddleware>>();

//                try
//                {
//                    await SeedUsers(dbContext, logger);
//                    await _next(context);
//                }
//                catch (Exception ex)
//                {
//                    logger.LogError(ex, "Error occurred during user seeding");
//                }
//            }

//        }

//        private async Task SeedUsers(DataContext context, ILogger logger)
//        {
//            if (await context.Users.AnyAsync())
//            {
//                logger.LogInformation("Users already exist. Skipping seeding.");
//                return;
//            }

//            var users = GetSeedUsers();
//            int userId = 0;

//            foreach (var user in users)
//            {
//                using var hmac = new HMACSHA512();
//                userId++;
//                user.Id = userId;
//                user.UserName = user.UserName.ToLower();
//                user.PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("Pa$$w0rd"));
//                user.PasswordSalt = hmac.Key;

//                context.Users.Add(user);
//                await context.SaveChangesAsync();
//            }

//            logger.LogInformation($"Seeded {users.Count} users successfully.");
//        }

//        private List<AppUser> GetSeedUsers()
//        {
//            return new List<AppUser>
//            {
//                new AppUser
//                {
//                    UserName = "Lisa",
//                    Gender = "female",
//                    DateOfBirth = new DateTime(1956, 7, 22),
//                    KnownAs = "Lisa",
//                    Created = new DateTime(2024, 11, 15),
//                    LastActive = new DateTime(2024, 11, 26),
//                    Introduction = "Being yourself is essential. I enjoy finding beauty in simple things and connecting with like-minded individuals.",
//                    LookingFor = "Looking to meet someone kind and understanding, who enjoys meaningful conversations and shared adventures.",
//                    Interests = "Photography, exploring nature, and writing poetry.",
//                    City = "Greenbush",
//                    Country = "Martinique",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/women/54.jpg",
//                            IsMain = true
//                        }
//                    }
//                },
//                new AppUser
//                {
//                    UserName = "Karen",
//                    Gender = "female",
//                    DateOfBirth = new DateTime(1995, 10, 12),
//                    KnownAs = "Karen",
//                    Created = new DateTime(2024, 11, 12),
//                    LastActive = new DateTime(2024, 11, 25),
//                    Introduction = "I believe life is about continuous growth, kindness, and finding joy in small moments.",
//                    LookingFor = "Seeking a partner who values authenticity and is passionate about life.",
//                    Interests = "Traveling, reading, and painting.",
//                    City = "Celeryville",
//                    Country = "Grenada",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/women/50.jpg",
//                            IsMain = true
//                        }
//                    }
//                },
//                new AppUser
//                {
//                    UserName = "Margo",
//                    Gender = "female",
//                    DateOfBirth = new DateTime(1959, 1, 24),
//                    KnownAs = "Margo",
//                    Created = new DateTime(2024, 11, 10),
//                    LastActive = new DateTime(2024, 11, 20),
//                    Introduction = "I enjoy discovering new cultures, connecting with people, and sharing stories that inspire.",
//                    LookingFor = "Hoping to find someone who enjoys life's adventures and shares a love for learning.",
//                    Interests = "Cooking, yoga, and historical documentaries.",
//                    City = "Rosewood",
//                    Country = "Svalbard and Jan Mayen Islands",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/women/14.jpg",
//                            IsMain = true
//                        }
//                    }
//                },
//                new AppUser
//                {
//                    UserName = "Lois",
//                    Gender = "female",
//                    DateOfBirth = new DateTime(1988, 6, 22),
//                    KnownAs = "Lois",
//                    Created = new DateTime(2024, 11, 18),
//                    LastActive = new DateTime(2024, 11, 26),
//                    Introduction = "A lover of adventure and meaningful conversations. I appreciate the beauty of life and cherish every moment.",
//                    LookingFor = "Looking for someone kind, optimistic, and ready to embrace life fully.",
//                    Interests = "Hiking, photography, and discovering new cuisines.",
//                    City = "Orviston",
//                    Country = "Zimbabwe",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/women/11.jpg",
//                            IsMain = true
//                        }
//                    }
//                },
//                new AppUser
//                {
//                    UserName = "Ruthie",
//                    Gender = "female",
//                    DateOfBirth = new DateTime(1956, 1, 12),
//                    KnownAs = "Ruthie",
//                    Created = new DateTime(2024, 11, 5),
//                    LastActive = new DateTime(2024, 11, 25),
//                    Introduction = "Happiness comes from within. I love laughter, exploring nature, and spending time with loved ones.",
//                    LookingFor = "Seeking someone who shares my love for life and enjoys heartfelt conversations.",
//                    Interests = "Gardening, painting, and watching classic movies.",
//                    City = "Germanton",
//                    Country = "Antigua and Barbuda",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/women/84.jpg",
//                            IsMain = true
//                        }
//                    }
//                },
//                new AppUser
//                {
//                    UserName = "Todd",
//                    Gender = "male",
//                    DateOfBirth = new DateTime(1950, 2, 7),
//                    KnownAs = "Todd",
//                    Created = new DateTime(2024, 11, 8),
//                    LastActive = new DateTime(2024, 11, 24),
//                    Introduction = "I enjoy the simpler things in life, from meaningful conversations to quiet walks in the park.",
//                    LookingFor = "Looking to connect with someone thoughtful and kind-hearted.",
//                    Interests = "Golfing, reading, and volunteering.",
//                    City = "Cliff",
//                    Country = "British Indian Ocean Territory",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/men/90.jpg",
//                            IsMain = true
//                        }
//                    }
//                },
//                new AppUser
//                {
//                    UserName = "Porter",
//                    Gender = "male",
//                    DateOfBirth = new DateTime(1967, 4, 9),
//                    KnownAs = "Porter",
//                    Created = new DateTime(2024, 11, 7),
//                    LastActive = new DateTime(2024, 11, 26),
//                    Introduction = "Life is a journey of discovery. I value honesty, kindness, and good company.",
//                    LookingFor = "Seeking someone who is adventurous and enjoys life's journey.",
//                    Interests = "Fishing, traveling, and learning new skills.",
//                    City = "Welda",
//                    Country = "Christmas Island",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/men/87.jpg",
//                            IsMain = true
//                        }
//                    }
//                },
//                new AppUser
//                {
//                    UserName = "Mayo",
//                    Gender = "male",
//                    DateOfBirth = new DateTime(1990, 3, 23),
//                    KnownAs = "Mayo",
//                    Created = new DateTime(2024, 11, 16),
//                    LastActive = new DateTime(2024, 11, 25),
//                    Introduction = "Passionate about technology and innovation. I enjoy challenging myself and learning new things.",
//                    LookingFor = "Looking for someone who appreciates intellectual conversations and has a great sense of humor.",
//                    Interests = "Coding, gaming, and basketball.",
//                    City = "Clarence",
//                    Country = "Burkina Faso",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/men/57.jpg",
//                            IsMain = true
//                        }
//                    }
//                },
//                new AppUser
//                {
//                    UserName = "Skinner",
//                    Gender = "male",
//                    DateOfBirth = new DateTime(1952, 12, 1),
//                    KnownAs = "Skinner",
//                    Created = new DateTime(2024, 11, 2),
//                    LastActive = new DateTime(2024, 11, 22),
//                    Introduction = "I believe in creating memories that last a lifetime. Exploring new places and meeting new people bring me joy.",
//                    LookingFor = "Hoping to meet someone who shares my zest for life and adventure.",
//                    Interests = "Woodworking, traveling, and classic literature.",
//                    City = "Herald",
//                    Country = "Poland",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/men/11.jpg",
//                            IsMain = true
//                        }
//                    }
//                },
//                new AppUser
//                {
//                    UserName = "Davis",
//                    Gender = "male",
//                    DateOfBirth = new DateTime(1978, 3, 20),
//                    KnownAs = "Davis",
//                    Created = new DateTime(2024, 11, 4),
//                    LastActive = new DateTime(2024, 11, 20),
//                    Introduction = "Kind-hearted and easy-going. I value meaningful relationships and love exploring the unknown.",
//                    LookingFor = "Seeking a genuine connection with someone who shares similar values.",
//                    Interests = "Cooking, hiking, and playing the guitar.",
//                    City = "Lupton",
//                    Country = "Luxembourg",
//                    Photos = new List<Photo>
//                    {
//                        new Photo
//                        {
//                            Url = "https://randomuser.me/api/portraits/men/93.jpg",
//                            IsMain = true
//                        }
//                    }
//                }
//            };
//        }
//    }


//    public static class SeedUsersMiddlewareExtensions
//    {
//        public static IApplicationBuilder UseUsersSeed(
//            this IApplicationBuilder builder)
//        {
//            return builder.UseMiddleware<SeedUsersMiddleware>();
//        }
//    }
//}
