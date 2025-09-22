namespace PRODUCT.Domain.Dto
{
    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public ApiResponse(int statuscode,string msg,T data = default)
        {
            StatusCode = statuscode;
            Message = msg;
            Data = data;
        }
    }
}
