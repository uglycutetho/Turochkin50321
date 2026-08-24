namespace Turochkin50321.UI.Services;

public interface IProductService
{
    /// <summary>
    /// Получение списка объектов с пагинацией
    /// </summary>
    /// <param name="categoryNormalizedName">
    /// Нормализованное имя категории для фильтрации
    /// </param>
    /// <param name="pageNo">Номер страницы списка</param>
    /// <returns>Список объектов текущей страницы</returns>
    public Task<ResponseData<ListModel<EquipmentModel>>> GetProductListAsync(
        string? categoryNormalizedName,
        int pageNo = 1);

    /// <summary>
    /// Получение полного списка моделей оборудования без пагинации
    /// </summary>
    /// <returns>Все модели оборудования</returns>
    public Task<ResponseData<IEnumerable<EquipmentModel>>> GetAllProductsAsync();

    /// <summary>
    /// Поиск объекта по Id
    /// </summary>
    /// <param name="id">Идентификатор объекта</param>
    /// <returns>Найденный объект или null, если объект не найден</returns>
    public Task<ResponseData<EquipmentModel>> GetProductByIdAsync(int id);

    /// <summary>
    /// Обновление объекта
    /// </summary>
    /// <param name="id">Id изменяемого объекта</param>
    /// <param name="product">Объект с новыми параметрами</param>
    /// <param name="formFile">Файл изображения</param>
    public Task UpdateProductAsync(
        int id,
        EquipmentModel product,
        IFormFile? formFile);

    /// <summary>
    /// Удаление объекта
    /// </summary>
    /// <param name="id">Id удаляемого объекта</param>
    public Task DeleteProductAsync(int id);

    /// <summary>
    /// Создание объекта
    /// </summary>
    /// <param name="product">Новый объект</param>
    /// <param name="formFile">Файл изображения</param>
    /// <returns>Созданный объект</returns>
    public Task<ResponseData<EquipmentModel>> CreateProductAsync(
        EquipmentModel product,
        IFormFile? formFile);
}