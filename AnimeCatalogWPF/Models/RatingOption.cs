namespace AnimeCatalogWPF.Models
{
    public class RatingOption
    {
        public int Id { get; set; }
        public decimal Value { get; set; }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}



