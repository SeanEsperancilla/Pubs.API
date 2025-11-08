namespace Pubs.API.Dto
{
    public class SaleDto
    {
        public string StorId { get; set; }
        public string OrdNum { get; set; }
        public string TitleId { get; set; }
        public DateTime? SaleDate { get; set; }
        public int Qty { get; set; }
        public decimal? Payterms { get; set; }
    }
}
