using DrinkStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DrinkStore.Data
{
    public static class SampleDataSeeder
    {
        public static async Task SeedDevelopmentDataAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DrinkStoreDb>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var adminUser = await EnsureUserAsync(
                userManager,
                email: "admin@drinkstore.local",
                password: "Admin1234",
                fullName: "Quản trị viên I-Hutech",
                roles: new[] { "Admin", "ShiftManager" });

            var staffUser = await EnsureUserAsync(
                userManager,
                email: "staff@drinkstore.local",
                password: "Staff1234",
                fullName: "Nhân viên quầy I-Hutech",
                roles: new[] { "Staff" });

            var customerUser = await EnsureUserAsync(
                userManager,
                email: "customer@drinkstore.local",
                password: "Customer1234",
                fullName: "Khách hàng mẫu",
                roles: new[] { "Customer" });

            await EnsureStaffProfileAsync(db, staffUser.Email!, staffUser.FullName, "NV001", "Ca sáng (07:00 - 15:00)");
            await EnsureStaffProfileAsync(db, adminUser.Email!, adminUser.FullName, "AD001", "Quản lý toàn thời gian");

            var categories = await EnsureCategoriesAsync(db);
            await EnsureSizesAsync(db);
            await EnsureToppingsAsync(db);
            var ingredients = await EnsureIngredientsAsync(db);
            var menuItems = await EnsureMenuItemsAsync(db, categories);
            await EnsureRecipesAsync(db, menuItems, ingredients);
            await EnsureCouponsAsync(db);
            await EnsureSampleReviewsAsync(db, menuItems, customerUser);
        }

        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string fullName,
            string[] roles)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName
                };

                var createResult = await userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Không thể tạo tài khoản mẫu {email}: {errors}");
                }
            }

            foreach (var role in roles)
            {
                if (!await userManager.IsInRoleAsync(user, role))
                {
                    var roleResult = await userManager.AddToRoleAsync(user, role);
                    if (!roleResult.Succeeded)
                    {
                        var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Không thể gán role {role} cho {email}: {errors}");
                    }
                }
            }

            return user;
        }

        private static async Task EnsureStaffProfileAsync(
            DrinkStoreDb db,
            string email,
            string name,
            string employeeCode,
            string shiftSchedule)
        {
            if (await db.ShiftManagers.AnyAsync(x => x.Email == email))
                return;

            db.ShiftManagers.Add(new ShiftManager
            {
                Name = name,
                Email = email,
                Phone = "0900000001",
                EmployeeCode = employeeCode,
                ShiftSchedule = shiftSchedule
            });
            await db.SaveChangesAsync();
        }

        private static async Task<Dictionary<string, Category>> EnsureCategoriesAsync(DrinkStoreDb db)
        {
            var seedList = new[]
            {
                new Category { Name = "Cà phê", Slug = "ca-phe", Description = "Cà phê phin rang xay truyền thống và biến tấu đậm vị.", DisplayOrder = 1, Active = true },
                new Category { Name = "Trà sữa", Slug = "tra-sua", Description = "Trà sữa thơm ngậy vị trà cùng nhiều topping hấp dẫn.", DisplayOrder = 2, Active = true },
                new Category { Name = "Trà trái cây", Slug = "tra-trai-cay", Description = "Trà ủ lạnh thanh mát kết hợp trái cây tươi tự nhiên.", DisplayOrder = 3, Active = true },
                new Category { Name = "Nước ép", Slug = "nuoc-ep", Description = "Nước ép trái cây nguyên chất giàu vitamin, ép tươi mỗi ly.", DisplayOrder = 4, Active = true },
                new Category { Name = "Matcha & Đá xay", Slug = "matcha-da-xay", Description = "Bột matcha Nhật Bản êm dịu kết hợp sữa tươi và kem béo.", DisplayOrder = 5, Active = true }
            };

            var existing = await db.Categories.ToDictionaryAsync(x => x.Name, StringComparer.OrdinalIgnoreCase);
            var added = false;

            foreach (var item in seedList)
            {
                if (!existing.ContainsKey(item.Name))
                {
                    db.Categories.Add(item);
                    existing[item.Name] = item;
                    added = true;
                }
            }

            if (added)
                await db.SaveChangesAsync();

            return existing;
        }

        private static async Task EnsureSizesAsync(DrinkStoreDb db)
        {
            var seedList = new[]
            {
                new DrinkSize { Code = "S", Name = "Size S (Nhỏ)", PriceAdjustment = -5000m, RecipeMultiplier = 0.80m, DisplayOrder = 1, Active = true },
                new DrinkSize { Code = "M", Name = "Size M (Vừa)", PriceAdjustment = 0m, RecipeMultiplier = 1.00m, DisplayOrder = 2, Active = true },
                new DrinkSize { Code = "L", Name = "Size L (Lớn)", PriceAdjustment = 8000m, RecipeMultiplier = 1.30m, DisplayOrder = 3, Active = true }
            };

            var existing = await db.DrinkSizes.Select(x => x.Code).ToHashSetAsync(StringComparer.OrdinalIgnoreCase);
            var added = false;
            foreach (var item in seedList)
            {
                if (!existing.Contains(item.Code))
                {
                    db.DrinkSizes.Add(item);
                    added = true;
                }
            }

            if (added)
                await db.SaveChangesAsync();
        }

        private static async Task EnsureToppingsAsync(DrinkStoreDb db)
        {
            var seedList = new[]
            {
                new Topping { Name = "Trân châu đen", Price = 7000m, Active = true },
                new Topping { Name = "Trân châu trắng", Price = 8000m, Active = true },
                new Topping { Name = "Thạch đào", Price = 8000m, Active = true },
                new Topping { Name = "Thạch cà phê", Price = 8000m, Active = true },
                new Topping { Name = "Pudding trứng", Price = 10000m, Active = true },
                new Topping { Name = "Kem cheese", Price = 12000m, Active = true }
            };

            var existing = await db.Toppings.Select(x => x.Name).ToHashSetAsync(StringComparer.OrdinalIgnoreCase);
            var added = false;
            foreach (var item in seedList)
            {
                if (!existing.Contains(item.Name))
                {
                    db.Toppings.Add(item);
                    added = true;
                }
            }

            if (added)
                await db.SaveChangesAsync();
        }

        private static async Task<Dictionary<string, Ingredient>> EnsureIngredientsAsync(DrinkStoreDb db)
        {
            var seedList = new[]
            {
                new Ingredient { Name = "Cà phê rang xay", Unit = "g", OnHand = 3000m, Reserved = 0m, ReorderThreshold = 300m },
                new Ingredient { Name = "Sữa đặc", Unit = "ml", OnHand = 4000m, Reserved = 0m, ReorderThreshold = 500m },
                new Ingredient { Name = "Sữa tươi", Unit = "ml", OnHand = 6000m, Reserved = 0m, ReorderThreshold = 1000m },
                new Ingredient { Name = "Bột Matcha", Unit = "g", OnHand = 600m, Reserved = 0m, ReorderThreshold = 100m },
                new Ingredient { Name = "Trà đen", Unit = "g", OnHand = 2000m, Reserved = 0m, ReorderThreshold = 250m },
                new Ingredient { Name = "Trà Oolong", Unit = "g", OnHand = 1500m, Reserved = 0m, ReorderThreshold = 250m },
                new Ingredient { Name = "Syrup đào", Unit = "ml", OnHand = 2000m, Reserved = 0m, ReorderThreshold = 300m },
                new Ingredient { Name = "Đào ngâm", Unit = "g", OnHand = 2000m, Reserved = 0m, ReorderThreshold = 400m },
                new Ingredient { Name = "Vải ngâm", Unit = "g", OnHand = 2000m, Reserved = 0m, ReorderThreshold = 400m },
                new Ingredient { Name = "Hạt sen", Unit = "g", OnHand = 1500m, Reserved = 0m, ReorderThreshold = 300m },
                new Ingredient { Name = "Trân châu đen", Unit = "g", OnHand = 3000m, Reserved = 0m, ReorderThreshold = 500m },
                new Ingredient { Name = "Syrup đường", Unit = "ml", OnHand = 4000m, Reserved = 0m, ReorderThreshold = 500m },
                new Ingredient { Name = "Kem béo / cheese", Unit = "ml", OnHand = 2500m, Reserved = 0m, ReorderThreshold = 400m },
                new Ingredient { Name = "Cam tươi", Unit = "g", OnHand = 5000m, Reserved = 0m, ReorderThreshold = 800m },
                new Ingredient { Name = "Dưa hấu tươi", Unit = "g", OnHand = 5000m, Reserved = 0m, ReorderThreshold = 800m }
            };

            var existing = await db.Ingredients.ToDictionaryAsync(x => x.Name, StringComparer.OrdinalIgnoreCase);
            var added = false;

            foreach (var item in seedList)
            {
                if (!existing.ContainsKey(item.Name))
                {
                    db.Ingredients.Add(item);
                    existing[item.Name] = item;
                    added = true;
                }
            }

            if (added)
                await db.SaveChangesAsync();

            return existing;
        }

        private static async Task<Dictionary<string, MenuItem>> EnsureMenuItemsAsync(
            DrinkStoreDb db,
            Dictionary<string, Category> categories)
        {
            var definitions = new (string Name, string CategoryName, decimal Price, string ImageUrl, string Description)[]
            {
                ("Cà phê sữa đá", "Cà phê", 29000m, "/images/caphesua.jpg", "Cà phê phin đậm vị hòa quyện cùng sữa đặc thơm béo và đá viên mát lạnh."),
                ("Phin đen đá", "Cà phê", 25000m, "/images/caphesua.jpg", "Cà phê phin nguyên chất đậm đà, hương rang mộc chuẩn vị Việt."),
                ("Bạc xỉu đá", "Cà phê", 35000m, "/images/bacxiu.jpg", "Nhiều sữa tươi và sữa đặc béo mịn kết hợp chút cà phê thơm nồng phía trên."),
                ("Cà phê muối I-Hutech", "Cà phê", 39000m, "/images/bacxiu.jpg", "Cà phê phin đậm vị phủ lớp kem muối béo mặn nhẹ độc đáo."),

                ("Trà sữa trân châu", "Trà sữa", 42000m, "/images/trasua.jpg", "Trà sữa thơm ngậy vị trà đen cùng trân châu đường đen dẻo mềm."),
                ("Trà sữa Oolong nướng", "Trà sữa", 45000m, "/images/trasua.jpg", "Hương trà Oolong rang thơm hậu vị ngọt thanh hòa quyện sữa tươi."),
                ("Trà sữa kem cheese", "Trà sữa", 49000m, "/images/trasua.jpg", "Trà sữa đậm trà kết hợp lớp kem cheese sánh mịn béo ngậy."),

                ("Trà đào cam sả", "Trà trái cây", 39000m, "/images/tradao.jpg", "Trà đen ủ lạnh thanh mát kết hợp đào ngâm, cam tươi và hương sả dịu nhẹ."),
                ("Trà vải hạt sen", "Trà trái cây", 42000m, "/images/travai.jpg", "Trà thanh dịu hòa quyện vị vải ngọt thơm và hạt sen bùi bùi."),
                ("Trà sen vàng thanh mát", "Trà trái cây", 45000m, "/images/travai.jpg", "Trà Oolong hương sen thanh tao kết hợp hạt sen và lớp kem nhẹ."),

                ("Nước ép cam tươi", "Nước ép", 39000m, "/images/nuocepcam.jpg", "Cam tươi vắt nguyên chất mỗi ly, giàu vitamin C và sảng khoái tức thì."),
                ("Nước ép dưa hấu mát lạnh", "Nước ép", 35000m, "/images/nuocepduahau.jpg", "Dưa hấu đỏ ngọt tự nhiên ép lạnh giải nhiệt cực đã cho ngày nắng."),

                ("Matcha Latte", "Matcha & Đá xay", 45000m, "/images/matcha.jpg", "Bột matcha Nhật Bản êm dịu kết hợp cùng sữa tươi thanh béo."),
                ("Matcha kem cheese", "Matcha & Đá xay", 52000m, "/images/matcha.jpg", "Matcha Uji đậm hương trà xanh phủ lớp kem cheese mịn mượt.")
            };

            var existing = await db.MenuItems.ToDictionaryAsync(x => x.Name, StringComparer.OrdinalIgnoreCase);
            var changed = false;

            foreach (var def in definitions)
            {
                var categoryId = categories.TryGetValue(def.CategoryName, out var cat) ? cat.CategoryId : (int?)null;

                if (!existing.TryGetValue(def.Name, out var item))
                {
                    item = new MenuItem
                    {
                        Name = def.Name,
                        Description = def.Description,
                        BasePrice = def.Price,
                        Active = true,
                        ImageUrl = def.ImageUrl,
                        CategoryId = categoryId
                    };
                    db.MenuItems.Add(item);
                    existing[def.Name] = item;
                    changed = true;
                }
                else if (item.CategoryId == null && categoryId != null)
                {
                    item.CategoryId = categoryId;
                    changed = true;
                }
            }

            if (changed)
                await db.SaveChangesAsync();

            return existing;
        }

        private static async Task EnsureRecipesAsync(
            DrinkStoreDb db,
            Dictionary<string, MenuItem> menuItems,
            Dictionary<string, Ingredient> ingredients)
        {
            var definitions = new (string DrinkName, string Instructions, (string IngredientName, decimal Amount)[] Parts)[]
            {
                ("Cà phê sữa đá", "Ủ phin cà phê nóng, rót vào sữa đặc, khuấy đều và thêm đá.", new[] { ("Cà phê rang xay", 25m), ("Sữa đặc", 35m) }),
                ("Phin đen đá", "Ủ phin cà phê nóng, thêm syrup đường vừa vị và đá viên.", new[] { ("Cà phê rang xay", 25m), ("Syrup đường", 15m) }),
                ("Bạc xỉu đá", "Pha sữa tươi cùng sữa đặc, thêm đá và rót cà phê phin tạo tầng.", new[] { ("Cà phê rang xay", 15m), ("Sữa đặc", 30m), ("Sữa tươi", 120m) }),
                ("Cà phê muối I-Hutech", "Ủ cà phê phin, thêm sữa đặc và đá, phủ lớp kem muối phía trên.", new[] { ("Cà phê rang xay", 25m), ("Sữa đặc", 25m), ("Kem béo / cheese", 35m) }),

                ("Trà sữa trân châu", "Pha trà đen với sữa tươi và syrup đường, thêm đá và trân châu đen.", new[] { ("Trà đen", 12m), ("Sữa tươi", 150m), ("Trân châu đen", 50m), ("Syrup đường", 25m) }),
                ("Trà sữa Oolong nướng", "Ủ trà Oolong nướng, khuấy cùng sữa tươi và syrup đường, thêm đá.", new[] { ("Trà Oolong", 12m), ("Sữa tươi", 150m), ("Syrup đường", 25m) }),
                ("Trà sữa kem cheese", "Pha trà đen sữa tươi, thêm đá và phủ lớp kem cheese mịn.", new[] { ("Trà đen", 12m), ("Sữa tươi", 140m), ("Syrup đường", 20m), ("Kem béo / cheese", 45m) }),

                ("Trà đào cam sả", "Lắc trà đen ủ lạnh với syrup đào và syrup đường, thêm đá và lát đào ngâm.", new[] { ("Trà đen", 10m), ("Syrup đào", 30m), ("Đào ngâm", 40m), ("Syrup đường", 15m) }),
                ("Trà vải hạt sen", "Lắc trà đen với syrup đường, thêm đá, vải ngâm và hạt sen.", new[] { ("Trà đen", 10m), ("Vải ngâm", 45m), ("Hạt sen", 25m), ("Syrup đường", 20m) }),
                ("Trà sen vàng thanh mát", "Pha trà Oolong ướp lạnh, thêm hạt sen và phủ lớp kem béo nhẹ.", new[] { ("Trà Oolong", 10m), ("Hạt sen", 30m), ("Kem béo / cheese", 35m), ("Syrup đường", 20m) }),

                ("Nước ép cam tươi", "Vắt cam tươi nguyên chất, thêm chút syrup đường và đá viên.", new[] { ("Cam tươi", 250m), ("Syrup đường", 15m) }),
                ("Nước ép dưa hấu mát lạnh", "Ép lạnh dưa hấu tươi, thêm đá và chút syrup đường.", new[] { ("Dưa hấu tươi", 280m), ("Syrup đường", 10m) }),

                ("Matcha Latte", "Đánh tan bột matcha với nước ấm, rót lên sữa tươi và syrup đường cùng đá.", new[] { ("Bột Matcha", 8m), ("Sữa tươi", 180m), ("Syrup đường", 20m) }),
                ("Matcha kem cheese", "Pha Matcha Latte cùng sữa tươi, phủ thêm lớp kem cheese béo mịn.", new[] { ("Bột Matcha", 8m), ("Sữa tươi", 160m), ("Syrup đường", 20m), ("Kem béo / cheese", 45m) })
            };

            var existingRecipeMenuIds = await db.Recipes
                .Where(x => x.Size == "M")
                .Select(x => x.MenuItemId)
                .ToHashSetAsync();

            var added = false;

            foreach (var def in definitions)
            {
                if (!menuItems.TryGetValue(def.DrinkName, out var menuItem))
                    continue;
                if (existingRecipeMenuIds.Contains(menuItem.ItemId))
                    continue;

                var recipe = new Recipe
                {
                    MenuItemId = menuItem.ItemId,
                    Size = "M",
                    Instructions = def.Instructions
                };

                foreach (var (ingredientName, amount) in def.Parts)
                {
                    if (!ingredients.TryGetValue(ingredientName, out var ingredient))
                        continue;

                    recipe.RecipeItems.Add(new RecipeItem
                    {
                        IngredientId = ingredient.IngredientId,
                        RequiredAmount = amount,
                        Unit = ingredient.Unit
                    });
                }

                db.Recipes.Add(recipe);
                existingRecipeMenuIds.Add(menuItem.ItemId);
                added = true;
            }

            if (added)
                await db.SaveChangesAsync();
        }

        private static async Task EnsureCouponsAsync(DrinkStoreDb db)
        {
            var todayUtc = DateTime.UtcNow.Date;
            var seedCoupons = new[]
            {
                new Coupon { Code = "WELCOME10", Percentage = 10m, MinOrderValue = 50000m, ValidFrom = todayUtc.AddDays(-1), ValidTo = todayUtc.AddDays(90) },
                new Coupon { Code = "IHUTECH15", Percentage = 15m, MinOrderValue = 100000m, ValidFrom = todayUtc.AddDays(-1), ValidTo = todayUtc.AddDays(90) }
            };

            var existing = await db.Coupons.Select(x => x.Code).ToHashSetAsync(StringComparer.OrdinalIgnoreCase);
            var added = false;

            foreach (var coupon in seedCoupons)
            {
                if (!existing.Contains(coupon.Code))
                {
                    db.Coupons.Add(coupon);
                    added = true;
                }
            }

            if (added)
                await db.SaveChangesAsync();
        }

        private static async Task EnsureSampleReviewsAsync(
            DrinkStoreDb db,
            Dictionary<string, MenuItem> menuItems,
            ApplicationUser customerUser)
        {
            if (await db.ProductReviews.AnyAsync())
                return;

            var reviews = new (string DrinkName, int Rating, string Comment)[]
            {
                ("Cà phê sữa đá", 5, "Cà phê phin rất đậm và thơm, chọn 70% đường uống vừa miệng cực kỳ!"),
                ("Trà sữa trân châu", 5, "Trà thơm rõ vị, trân châu mềm dẻo, thêm kem cheese siêu ngon."),
                ("Trà đào cam sả", 5, "Rất thanh mát, miếng đào giòn và hương sả dịu nhẹ."),
                ("Nước ép cam tươi", 4, "Cam vắt tươi nguyên chất, uống mát lạnh và không bị gắt đường.")
            };

            var added = false;
            foreach (var (drinkName, rating, comment) in reviews)
            {
                if (!menuItems.TryGetValue(drinkName, out var item))
                    continue;

                db.ProductReviews.Add(new ProductReview
                {
                    MenuItemId = item.ItemId,
                    IdentityUserId = customerUser.Id,
                    ReviewerName = customerUser.FullName,
                    Rating = rating,
                    Comment = comment,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                });
                added = true;
            }

            if (added)
                await db.SaveChangesAsync();
        }
    }
}
