using System.Collections.Generic;

namespace cook_share.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public decimal Rating { get; set; }
        public int PrepMinutes { get; set; }
        public int CookMinutes { get; set; }
        public List<string> Tags { get; set; } = new();

        // 新增欄位：類別與難度（供篩選用）
        public string Category { get; set; } = "";
        public string Difficulty { get; set; } = ""; // "簡單","中等","困難"
    }
}
