using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using cook_share.Models;
using Microsoft.AspNetCore.Mvc;

namespace cook_share.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // 假資料（實務上請從 DB 或 service 取得）
            var recipes = new List<Recipe>
            {
                new Recipe {
                    Id = 1,
                    Title = "經典番茄義大利麵",
                    Description = "美味的番茄肉醬義大利麵，濃郁的醬汁搭配彈牙麵條，是經典的家常料理。",
                    ImageUrl = "https://images.unsplash.com/photo-1604908177522-0f64f4f3a3d8?q=80&w=800&auto=format&fit=crop",
                    Rating = 4.6m,
                    PrepMinutes = 10,
                    CookMinutes = 25,
                    Tags = new List<string> { "義大利麵", "家常" },
                    Category = "麵食",
                    Difficulty = "簡單",
                    Ingredients = new List<string> { "義大利麵 200g", "番茄 2 顆", "絞肉 150g", "洋蔥 1/2 顆", "橄欖油 1 大匙", "鹽與胡椒 適量" },
                    VideoUrl = "https://www.youtube.com/watch?v=N22fs6vV78E"
                },
                new Recipe {
                    Id = 2,
                    Title = "清爽雞絲冷麵",
                    Description = "冰涼口感搭配細緻雞絲，適合夏日的輕食選擇。",
                    ImageUrl = "https://images.unsplash.com/photo-1523986371872-9d3ba2e2f642?q=80&w=800&auto=format&fit=crop",
                    Rating = 4.8m,
                    PrepMinutes = 15,
                    CookMinutes = 20,
                    Tags = new List<string> { "麵食", "冷盤" },
                    Category = "麵食",
                    Difficulty = "中等",
                    Ingredients = new List<string> { "冷麵 200g", "雞胸肉 150g", "小黃瓜 1 根", "醬油 1 大匙", "白醋 1 大匙", "糖 1 小匙" },
                    VideoUrl = "https://www.youtube.com/watch?v=tvxfBM1RCHA"
                },
                new Recipe {
                    Id = 3,
                    Title = "香濃南瓜湯",
                    Description = "柔滑的南瓜湯，低卡又營養，適合當餐前湯或輕食。",
                    ImageUrl = "https://images.unsplash.com/photo-1550547660-d9450f859349?q=80&w=800&auto=format&fit=crop",
                    Rating = 4.4m,
                    PrepMinutes = 20,
                    CookMinutes = 12,
                    Tags = new List<string> { "湯品", "暖胃" },
                    Category = "湯品",
                    Difficulty = "簡單",
                    Ingredients = new List<string> { "南瓜 400g", "洋蔥 1/2 顆", "奶油 1 大匙", "高湯 500ml", "鹽與胡椒 適量" },
                    VideoUrl = "https://www.youtube.com/watch?v=hm8eeERIPwA"
                },
                new Recipe {
                    Id = 4,
                    Title = "濃郁巧克力蛋糕",
                    Description = "香濃細膩的巧克力蛋糕，入口即化，是甜點愛好者的最愛。",
                    ImageUrl = "https://images.unsplash.com/photo-1504674900247-0877df9cc836?q=80&w=800&auto=format&fit=crop",
                    Rating = 4.7m,
                    PrepMinutes = 15,
                    CookMinutes = 30,
                    Tags = new List<string> { "甜點", "蛋糕" },
                    Category = "甜點",
                    Difficulty = "困難",
                    Ingredients = new List<string> { "低筋麵粉 200g", "可可粉 50g", "雞蛋 3 顆", "砂糖 150g", "奶油 100g" },
                    VideoUrl = "https://www.youtube.com/watch?v=Vc_g-3tjUto"
                }
            };

            // 讀取 query string 篩選參數
            var search = (Request.Query["search"].ToString() ?? "").Trim();
            var category = (Request.Query["category"].ToString() ?? "").Trim();
            var difficulty = (Request.Query["difficulty"].ToString() ?? "").Trim();

            // 逐步套用篩選
            var filtered = recipes.AsQueryable();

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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}



