namespace Pubs.API.Dto
{
    public class JobDto
    {
        public string JobId { get; set; }
        public string JobDesc { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
    }
}
