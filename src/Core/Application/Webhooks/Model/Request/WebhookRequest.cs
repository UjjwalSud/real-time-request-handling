using System.ComponentModel.DataAnnotations;

namespace RequestProcessing.Application.Webhooks.Model.Request;

public sealed class WebhookRequest  
{
    [Required]
    public string ExternalRequestId { get; set; } = string.Empty;

    [Required]
    public string Source { get; set; } = string.Empty;

    [Required]
    public string TargetApplicationId { get; set; } = string.Empty;

    [Required]
    public string CustomerName { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Amount { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

   
}
