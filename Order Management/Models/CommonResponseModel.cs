namespace Order_Management.Models
{
    public class CommonResponseModel<T>
    {
        public bool Status { get; set; }
        public List<T> Data { get; set; }
    }
}
