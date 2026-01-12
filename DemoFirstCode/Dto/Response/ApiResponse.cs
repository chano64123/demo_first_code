using System.Net;

namespace Api.Dto.Response;

public class ApiResponse {
    public bool Success { get; set; }
    public string DisplayMessage { get; set; } = string.Empty;
    public List<string> ErrorMessage { get; set; } = [];
    public HttpStatusCode StatusCode { get; set; }

    public void CreateResponseError(Exception ex) {
        Success = false;
        DisplayMessage = "Error interno en el servidor al procesar la solicitud.";
        ErrorMessage.Add(ex.Message);
        if(ex.Source != null)
            ErrorMessage.Add(ex.Source);
        if(ex.StackTrace != null)
            ErrorMessage.Add(ex.StackTrace);
        if(ex.InnerException != null)
            ErrorMessage.Add(nameof(ex.InnerException));
        StatusCode = HttpStatusCode.BadRequest;
    }

    public void CreateResponseError(Exception ex, string displayMessage) {
        Success = false;
        DisplayMessage = displayMessage;
        ErrorMessage.Add(ex.Message);
        if(ex.Source != null)
            ErrorMessage.Add(ex.Source);
        if(ex.StackTrace != null)
            ErrorMessage.Add(ex.StackTrace);
        if(ex.InnerException != null)
            ErrorMessage.Add(nameof(ex.InnerException));
        StatusCode = HttpStatusCode.BadRequest;
    }

    public void CreateResponseError(string displayMessage) {
        Success = false;
        DisplayMessage = displayMessage;
        StatusCode = HttpStatusCode.BadRequest;
    }

    public void CreateResponseError(string displayMessage, HttpStatusCode code) {
        Success = false;
        DisplayMessage = displayMessage;
        StatusCode = code;
    }

    public void CreateResponseConflict(string displayMessage) {
        Success = false;
        DisplayMessage = displayMessage;
        StatusCode = HttpStatusCode.Conflict;
    }

    public void CreateResponseBadRequest(string displayMessage) {
        Success = false;
        DisplayMessage = displayMessage;
        StatusCode = HttpStatusCode.BadRequest;
    }

    public void CreateResponseNotFound(string displayMessage) {
        Success = false;
        DisplayMessage = displayMessage;
        StatusCode = HttpStatusCode.NotFound;
    }

    public void CreateResponseUnauthorized(string displayMessage) {
        Success = false;
        DisplayMessage = displayMessage;
        StatusCode = HttpStatusCode.Unauthorized;
    }

    public void CreateResponseForbidden(string displayMessage) {
        Success = false;
        DisplayMessage = displayMessage;
        StatusCode = HttpStatusCode.Forbidden;
    }

    public void CreateResponsePreconditionRequired(string displayMessage) {
        Success = false;
        DisplayMessage = displayMessage;
        StatusCode = HttpStatusCode.PreconditionRequired;
    }

    public void CreateResponseTooManyRequests(string displayMessage) {
        Success = false;
        DisplayMessage = displayMessage;
        StatusCode = HttpStatusCode.TooManyRequests;
    }

    public void CreateResponseAdd(bool success, string displayMessage) {
        Success = success;
        DisplayMessage = displayMessage;
        StatusCode = success ? HttpStatusCode.Created : HttpStatusCode.BadRequest;
    }

    public void CreateResponseUpdate(bool success, string displayMessage) {
        Success = success;
        DisplayMessage = displayMessage;
        StatusCode = success ? HttpStatusCode.OK : HttpStatusCode.NotModified;
    }

    public void CreateResponseDelete(bool success, string displayMessage) {
        Success = success;
        DisplayMessage = displayMessage;
        StatusCode = success ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
    }

    public void CreateResponseOk(string displayMessage) {
        Success = true;
        DisplayMessage = displayMessage;
        StatusCode = HttpStatusCode.OK;
    }

    public void CreateResponseGeneric(bool success, string displayMessage) {
        Success = success;
        DisplayMessage = displayMessage;
        StatusCode = success ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
    }
}

public class ApiResponse<T> : ApiResponse where T : new() {
    public T Data { get; set; } = new();

    public void CreateResponseGeneric(bool success, T data, string displayMessage) {
        Success = success;
        Data = data;
        DisplayMessage = displayMessage;
        StatusCode = success ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
    }

    public void CreateResponseGet(bool success, T data, string displayMessage) {
        Success = success;
        Data = data;
        DisplayMessage = displayMessage;
        StatusCode = success ? HttpStatusCode.OK : HttpStatusCode.NotFound;
    }

    public void CreateResponseAdd(bool success, T data, string displayMessage) {
        Success = success;
        Data = data;
        DisplayMessage = displayMessage;
        StatusCode = success ? HttpStatusCode.Created : HttpStatusCode.BadRequest;
    }

    public void CreateResponseUpdate(bool success, T data, string displayMessage) {
        Success = success;
        Data = data;
        DisplayMessage = displayMessage;
        StatusCode = success ? HttpStatusCode.OK : HttpStatusCode.NotModified;
    }

    public void CreateResponseDelete(bool success, T data, string displayMessage) {
        Success = success;
        Data = data;
        DisplayMessage = displayMessage;
        StatusCode = success ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
    }
}
