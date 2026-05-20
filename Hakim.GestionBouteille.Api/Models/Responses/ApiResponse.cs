namespace Hakim.GestionBouteille.Api.Models.Responses
{
    /// <summary>Uniform envelope for every API response.</summary>
    public class ApiResponse<T>
    {
        public bool   Success { get; set; }
        public string Message { get; set; }
        public T      Data    { get; set; }

        public static ApiResponse<T> Ok(T data, string message = null) =>
            new ApiResponse<T> { Success = true,  Data = data, Message = message };

        public static ApiResponse<T> Fail(string message) =>
            new ApiResponse<T> { Success = false, Message = message };
    }

    public class ApiResponse : ApiResponse<object>
    {
        public static ApiResponse Ok(string message = null) =>
            new ApiResponse { Success = true, Message = message };

        public static new ApiResponse Fail(string message) =>
            new ApiResponse { Success = false, Message = message };
    }
}
