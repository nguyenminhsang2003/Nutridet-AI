namespace nutridet_ai_api.DTO
{
    public class OutputNutritionDto
    {
        public decimal? energyKcal { get; set; }
        public decimal? carbohydrateG { get; set; }
        public decimal? sugarG { get; set; }
        public decimal? proteinG { get; set; }
        public decimal? fatG { get; set; }
        public decimal? saturatedFatG { get; set; }
        public decimal? fiberG { get; set; }
        public decimal? sodiumMg { get; set; }
        public decimal? cholesterolMg { get; set; }

        public void Validate()
        {
            var values = new[]
            {
                energyKcal, carbohydrateG, sugarG, proteinG, fatG,
                saturatedFatG, fiberG, sodiumMg, cholesterolMg
            };

            if (values.Any(value => value < 0))
            {
                throw new InvalidOperationException("Nutrition values cannot be negative.");
            }
        }
    }
}
