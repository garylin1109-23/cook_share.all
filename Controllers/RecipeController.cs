using cook_share.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;  // ← 新增這行
using System.Collections.Generic;
using System.Linq;

namespace cook_share.Controllers
{
    public class RecipeController : Controller
    {
        // 假資料（實務上請從 DB 或 service 取得）
        private static List<Recipe> _recipes = new List<Recipe>
        {
            new Recipe {
                Id = 1,
                Title = "蒜泥白肉",
                Description = "川味經典涼菜，蒜香濃郁，肉片軟嫩。",
                ImageUrl = "https://images.unsplash.com/photo-1582169296194-e4d644c48063?q=80&w=800&auto=format&fit=crop",
                Rating = 4.5m,
                PrepMinutes = 30,
                Tags = new List<string> { "川菜", "冷盤" },
                Category = "中式",
                Difficulty = "簡單",
                Ingredients = new List<string> { "豬五花肉 200g", "蔥 20g", "薑 20g", "蒜頭 1/2 顆", "醬油膏 1 大匙", "糖與麻油 適量","自己喜好的蔬菜 50g","水 1/2杯" },
                VideoUrl = "https://youtu.be/jsooFrNozJ0?si=DIJJCsssmyeC3A0z"
            },
            new Recipe {
                Id = 2,
                Title = "威靈頓牛排",
                Description = "英式經典料理，嫩煎菲力牛排包裹蘑菇泥與酥皮，華麗又美味。",
                ImageUrl = "https://images.unsplash.com/photo-1588168333986-5078d3ae3976?q=80&w=800&auto=format&fit=crop",
                Rating = 4.8m,
                PrepMinutes = 90,
                Tags = new List<string> { "牛排", "高級料理" },
                Category = "西式",
                Difficulty = "困難",
                Ingredients = new List<string> { "菲力牛排 500g", "蘑菇 350g", "酥皮 4-5片", "帕瑪森火腿 4片", "黑胡椒 適量", "蛋黃 1個","紅酒 100ml","橄欖油 少許","保鮮膜 1捲","醬料刷 1副","鋁箔紙 1張" },
                VideoUrl = "https://youtu.be/GoatVxoLeNs?si=MA_OGmUhk1r9nKJa"
            },
            new Recipe {
                Id = 3,
                Title = "剝皮辣椒雞湯",
                Description = "台式經典湯品，剝皮辣椒的酸辣與雞肉的鮮甜完美結合，暖胃又開胃。",
                ImageUrl = "https://images.unsplash.com/photo-1569718212165-3a8278d5f624?q=80&w=800&auto=format&fit=crop",
                Rating = 4.4m,
                PrepMinutes = 40,
                Tags = new List<string> { "湯品", "台菜" },
                Category = "湯品",
                Difficulty = "中等",
                Ingredients = new List<string> { "去骨雞腿肉 2塊", "剝皮辣椒 適量(可罐頭)", "薑片 少許", "蒜頭 1/2顆", "鹽與胡椒 適量","蛤蜊 乾香菇 高麗菜 枸杞 (依自己喜好所安排)" },
                VideoUrl = "https://youtu.be/nFeUMAqqMbY?si=n6jZSaJSf8dYbt1V"
            },
            new Recipe {
                Id = 4,
                Title = "番茄炒蛋",
                Description = "家常經典菜色，酸甜的番茄配上滑嫩的炒蛋，簡單卻美味。",
                ImageUrl = "https://images.unsplash.com/photo-1612927601601-6638404737ce?q=80&w=800&auto=format&fit=crop",
                Rating = 3.8m,
                PrepMinutes = 10,
                Tags = new List<string> { "家常菜", "快炒" },
                Category = "中式",
                Difficulty = "簡單",
                Ingredients = new List<string> { "番茄 3顆", "雞蛋 4顆", "蔥花 適量", "糖 1小匙", "鹽 適量", "油 2大匙" },
                VideoUrl = "https://youtu.be/BndOnV_Fnqs?si=wXo04qXm8rtmPZIl"
            },
            new Recipe {
                Id = 5,
                Title = "西班牙海鮮燉飯",
                Description = "西班牙國民料理，金黃的番紅花米飯搭配新鮮海鮮，色香味俱全。",
                ImageUrl = "https://images.unsplash.com/photo-1534080564583-6be75777b70a?q=80&w=800&auto=format&fit=crop",
                Rating = 4.7m,
                PrepMinutes = 45,
                Tags = new List<string> { "海鮮", "異國" },
                Category = "西式",
                Difficulty = "困難",
                Ingredients = new List<string> { "西班牙米 300g", "蝦子 200g", "淡菜 150g", "透抽 100g", "番紅花 少許", "高湯 600ml", "番茄 2顆", "大蒜 3瓣", "橄欖油 3大匙" },
                VideoUrl = "https://youtu.be/SgxS5QFGgAg?si=Zgoii2EM_FMeLLPn"
            },
            new Recipe {
                Id = 6,
                Title = "紫菜蛋花湯",
                Description = "清爽的家常湯品，紫菜的海味搭配滑嫩的蛋花，簡單又營養。",
                ImageUrl = "https://images.unsplash.com/photo-1603105037880-880cd4edfb0d?q=80&w=800&auto=format&fit=crop",
                Rating = 3.5m,
                PrepMinutes = 10,
                Tags = new List<string> { "湯品", "快煮" },
                Category = "湯品",
                Difficulty = "中等",
                Ingredients = new List<string> { "紫菜 10g", "雞蛋 2顆", "水 800ml", "鹽 適量", "香油 1小匙", "蔥花 適量" },
                VideoUrl = "https://youtu.be/sUSg-QEnPMY?si=tNxTS-89Ck96NTuy"
            }
        };

        // ===== Index：瀏覽食譜列表（不需要登入）=====
        public IActionResult Index()
        {
            // 讀取 query string 篩選參數
            var search = (Request.Query["search"].ToString() ?? "").Trim();
            var category = (Request.Query["category"].ToString() ?? "").Trim();
            var difficulty = (Request.Query["difficulty"].ToString() ?? "").Trim();

            // 逐步套用篩選
            var filtered = _recipes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = filtered.Where(r =>
                    r.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    r.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    r.Tags.Any(t => t.Contains(search, StringComparison.OrdinalIgnoreCase))
                );
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                filtered = filtered.Where(r => string.Equals(r.Category, category, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(difficulty))
            {
                filtered = filtered.Where(r => string.Equals(r.Difficulty, difficulty, StringComparison.OrdinalIgnoreCase));
            }

            return View(filtered.ToList());
        }

        // ===== Add：顯示新增食譜表單（需要登入）=====
        [Authorize]  // ← 加上這個屬性
        public IActionResult Add()
        {
            // 傳遞一個全新的、空的 Recipe 物件給 Add View
            return View(new Recipe());
        }

        // ===== Add：處理新增食譜（需要登入）=====
        [Authorize]  // ← 加上這個屬性
        [HttpPost]
        [ValidateAntiForgeryToken]  // ← 建議加上防護
        public IActionResult Add(Recipe newRecipe, string TagsString, string IngredientsString)
        {
            // 產生一個新的唯一 ID，找到目前清單中最大的 ID，並加 1
            int newId = _recipes.Any() ? _recipes.Max(r => r.Id) + 1 : 1;
            newRecipe.Id = newId;

            // 處理 Tags 和 Ingredients 字串轉清單
            if (!string.IsNullOrWhiteSpace(TagsString))
            {
                newRecipe.Tags = TagsString.Split(new[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries)
                                           .Select(t => t.Trim())
                                           .ToList();
            }
            else
            {
                newRecipe.Tags = new List<string>();
            }

            if (!string.IsNullOrWhiteSpace(IngredientsString))
            {
                newRecipe.Ingredients = IngredientsString.Split(new[] { '\n', ',', '，' }, StringSplitOptions.RemoveEmptyEntries)
                                                         .Select(i => i.Trim())
                                                         .ToList();
            }
            else
            {
                newRecipe.Ingredients = new List<string>();
            }

            // 將新的食譜物件添加到靜態清單中
            _recipes.Add(newRecipe);

            // 新增完成後，重定向到食譜列表頁
            return RedirectToAction("Index");
        }

        // ===== Edit：顯示編輯食譜表單（需要登入）=====
        [Authorize]  // ← 加上這個屬性
        public IActionResult Edit(int id)
        {
            // 根據 ID 查找要編輯的食譜
            var recipeToEdit = _recipes.FirstOrDefault(r => r.Id == id);

            if (recipeToEdit == null)
            {
                return NotFound(); // 找不到食譜，返回 404
            }

            // 將找到的食譜傳遞給 Edit View
            return View(recipeToEdit);
        }

        // ===== Edit：處理編輯食譜（需要登入）=====
        [Authorize]  // ← 加上這個屬性
        [HttpPost]
        [ValidateAntiForgeryToken]  // ← 建議加上防護
        public IActionResult Edit(Recipe updatedRecipe, string TagsString, string IngredientsString)
        {
            // 處理 Tags 字串轉清單
            if (!string.IsNullOrWhiteSpace(TagsString))
            {
                // 將逗號分隔的字串拆分成清單，並去除前後空白
                updatedRecipe.Tags = TagsString.Split(new[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries)
                                               .Select(t => t.Trim())
                                               .ToList();
            }
            else
            {
                updatedRecipe.Tags = new List<string>();
            }

            // 處理 Ingredients 字串轉清單 (假設使用換行符號或逗號分隔)
            if (!string.IsNullOrWhiteSpace(IngredientsString))
            {
                updatedRecipe.Ingredients = IngredientsString.Split(new[] { '\n', ',', '，' }, StringSplitOptions.RemoveEmptyEntries)
                                                             .Select(i => i.Trim())
                                                             .ToList();
            }
            else
            {
                updatedRecipe.Ingredients = new List<string>();
            }

            // 查找清單中舊的食譜 (使用 ID)
            var existingRecipe = _recipes.FirstOrDefault(r => r.Id == updatedRecipe.Id);

            if (existingRecipe != null)
            {
                // 使用新傳入的資料覆蓋舊食譜的屬性（模擬資料庫更新）
                existingRecipe.Title = updatedRecipe.Title;
                existingRecipe.Description = updatedRecipe.Description;
                existingRecipe.ImageUrl = updatedRecipe.ImageUrl;
                existingRecipe.Rating = updatedRecipe.Rating;
                existingRecipe.PrepMinutes = updatedRecipe.PrepMinutes;
                existingRecipe.Tags = updatedRecipe.Tags;
                existingRecipe.Category = updatedRecipe.Category;
                existingRecipe.Difficulty = updatedRecipe.Difficulty;
                existingRecipe.Ingredients = updatedRecipe.Ingredients;
                existingRecipe.VideoUrl = updatedRecipe.VideoUrl;
            }

            // 重定向回列表頁
            return RedirectToAction("Index");
        }

        // ===== Delete：刪除食譜（需要登入）=====
        [Authorize]  // ← 加上這個屬性
        [HttpPost]
        [ValidateAntiForgeryToken]  // ← 建議加上防護
        public IActionResult Delete(int id)
        {
            // 根據 ID 查找要刪除的食譜
            var recipeToRemove = _recipes.FirstOrDefault(r => r.Id == id);

            if (recipeToRemove != null)
            {
                // 從靜態清單中移除該食譜
                _recipes.Remove(recipeToRemove);
            }

            // 刪除完成後，重定向回列表頁
            return RedirectToAction("Index");
        }
    }
}
