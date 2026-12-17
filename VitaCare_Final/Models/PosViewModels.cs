namespace Smart_Pharmacy_Management_System.ViewModels.Pos;

/// <summary>A medicine row shown in search results / alternatives.</summary>
public class MedicineSearchResultDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string? ActiveIngredient { get; set; }
    public decimal Price { get; set; }

    /// <summary>Sum of Quantity over non-expired batches (what can actually be sold now).</summary>
    public int Available { get; set; }
    public bool RequiresPrescription { get; set; }

}

public class CartLineRequest
{
    public int MedicineId { get; set; }
    public int Quantity { get; set; }
}

public class CheckoutRequest
{
    public List<CartLineRequest> Items { get; set; } = new();

    /// <summary>The cashier confirmed the interaction / prescription warnings.</summary>
    public bool Acknowledged { get; set; }
}

public class InteractionWarningDto
{
    public int Medicine1Id { get; set; }
    public string Medicine1Name { get; set; } = string.Empty;
    public int Medicine2Id { get; set; }
    public string Medicine2Name { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class PrescriptionWarningDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class PosWarningsDto
{
    public List<InteractionWarningDto> Interactions { get; set; } = new();
    public List<PrescriptionWarningDto> PrescriptionItems { get; set; } = new();
    public bool HasWarnings => Interactions.Count > 0 || PrescriptionItems.Count > 0;
}

public class CheckoutResultDto
{
    public int SaleId { get; set; }
    public decimal TotalAmount { get; set; }
}
