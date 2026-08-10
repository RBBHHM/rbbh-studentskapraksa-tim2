namespace DataProductsPortal.Services;

/// <summary>
/// Standardizovani Result pattern za API pozive sa podacima.
/// </summary>
/// <typeparam name="T">Tip podataka koji se vraća</typeparam>
public class Result<T>
{
    /// <summary>
    /// Indikator uspješnosti operacije
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// Podaci vraćeni iz API poziva (null ako nije uspjelo)
    /// </summary>
    public T? Data { get; init; }

    /// <summary>
    /// Poruka greške (null ako je uspjelo)
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// HTTP status code (opcionalno)
    /// </summary>
    public int? StatusCode { get; init; }

    /// <summary>
    /// Kreiranje uspješnog rezultata sa podacima
    /// </summary>
    public static Result<T> Success(T data) => new()
    {
        IsSuccess = true,
        Data = data
    };

    /// <summary>
    /// Kreiranje neuspješnog rezultata sa porukom greške
    /// </summary>
    public static Result<T> Failure(string error, int? statusCode = null) => new()
    {
        IsSuccess = false,
        ErrorMessage = error,
        StatusCode = statusCode
    };

    /// <summary>
    /// Implicit konverzija Result<T> u bool za lako testiranje uspješnosti
    /// </summary>
    public static implicit operator bool(Result<T> result) => result.IsSuccess;
}

/// <summary>
/// Result pattern za void operacije (bez vraćanja podataka).
/// Koristi se za POST, PUT, DELETE operacije gdje nije potreban response body.
/// </summary>
public class Result
{
    /// <summary>
    /// Indikator uspješnosti operacije
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// Poruka greške (null ako je uspjelo)
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// HTTP status code (opcionalno)
    /// </summary>
    public int? StatusCode { get; init; }

    /// <summary>
    /// Kreiranje uspješnog rezultata
    /// </summary>
    public static Result Success() => new() { IsSuccess = true };

    /// <summary>
    /// Kreiranje neuspješnog rezultata sa porukom greške
    /// </summary>
    public static Result Failure(string error, int? statusCode = null) => new()
    {
        IsSuccess = false,
        ErrorMessage = error,
        StatusCode = statusCode
    };

    /// <summary>
    /// Implicit konverzija Result u bool za lako testiranje uspješnosti
    /// </summary>
    public static implicit operator bool(Result result) => result.IsSuccess;
}
