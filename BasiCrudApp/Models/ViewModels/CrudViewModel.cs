namespace BasiCrudApp.Models.ViewModels;

public class CrudViewModel
{
    public CRUDModel CrudItem { get; set; } = new CRUDModel();
    
    public List<CRUDModel> CrudList { get; set; } = new List<CRUDModel>();
}