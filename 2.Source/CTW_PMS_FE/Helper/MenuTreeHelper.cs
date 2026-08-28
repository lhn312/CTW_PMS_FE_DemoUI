using CTW_PMS_FE.Models.Common;

namespace CTW_PMS_FE.Helper;

/// <summary>
/// Tiện ích xử lý cây menu: sort, flatten, tìm kiếm.
/// Dùng chung cho Menu.razor, MenuForm.razor và MenuPermissionForm.razor.
/// </summary>
public static class MenuTreeHelper
{
    /// <summary>
    /// Lấy danh sách menu con trực tiếp của một menu cha, sắp xếp theo Index rồi Name.
    /// </summary>
    public static IEnumerable<MenuModel> GetChildren(IEnumerable<MenuModel>? allMenus, int parentId)
    {
        return allMenus?
            .Where(m => m.ParentId.HasValue && m.ParentId.Value == parentId)
            .OrderBy(m => m.Index)
            .ThenBy(m => m.Name)
            ?? Enumerable.Empty<MenuModel>();
    }

    /// <summary>
    /// Lấy danh sách menu cha (không có ParentId), sắp xếp theo Index rồi Name.
    /// </summary>
    public static IEnumerable<MenuModel> GetParents(IEnumerable<MenuModel>? allMenus)
    {
        return allMenus?
            .Where(m => !m.ParentId.HasValue)
            .OrderBy(m => m.Index)
            .ThenBy(m => m.Name)
            ?? Enumerable.Empty<MenuModel>();
    }

    /// <summary>
    /// Flatten toàn bộ cây menu thành danh sách phẳng (cha trước, con sau) kèm cấp độ (0 = cha, 1 = con).
    /// Dùng cho bảng hiển thị phân quyền menu.
    /// </summary>
    public static IEnumerable<(MenuModel Menu, int Level)> FlattenTree(IEnumerable<MenuModel>? allMenus)
    {
        if (allMenus == null) yield break;

        foreach (var parent in GetParents(allMenus))
        {
            yield return (parent, 0);
            foreach (var child in GetChildren(allMenus, parent.Id))
            {
                yield return (child, 1);
            }
        }
    }

    /// <summary>
    /// Tạo danh sách (Value, Label) cho dropdown chọn menu cha.
    /// Loại trừ menu có Id = excludeId (khi edit để tránh chọn chính nó làm cha).
    /// </summary>
    public static IEnumerable<(string Value, string Label)> BuildParentDropdownItems(
        IEnumerable<MenuModel>? allMenus,
        int? excludeId = null)
    {
        yield return ("0", "-- Không có --");

        if (allMenus == null) yield break;

        foreach (var parent in GetParents(allMenus))
        {
            if (excludeId.HasValue && parent.Id == excludeId.Value) continue;

            yield return (parent.Id.ToString(), parent.Name);

            foreach (var child in GetChildren(allMenus, parent.Id))
            {
                if (excludeId.HasValue && child.Id == excludeId.Value) continue;
                yield return (child.Id.ToString(), $"-- {child.Name}");
            }
        }
    }

    /// <summary>
    /// Lấy tên menu cha từ danh sách toàn bộ menu.
    /// </summary>
    public static string GetParentName(IEnumerable<MenuModel>? allMenus, int? parentId)
    {
        if (!parentId.HasValue || allMenus == null) return string.Empty;
        return allMenus.FirstOrDefault(m => m.Id == parentId.Value)?.Name ?? string.Empty;
    }
}
