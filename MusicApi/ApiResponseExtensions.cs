namespace FinalProject
{
    public static class ApiResponseExtensions
    {
       public static ApiResponse Success(object data, string message = "Success") => new ApiResponse
        {
            Status = true,
            Message = message,
            Data = data,
        };

        public static ApiResponse Fail(string message,List<string> errors) => new ApiResponse
        {
            Status = false,
            Message = message,
            Errors = errors?? new List<string>()
        };
    }
}