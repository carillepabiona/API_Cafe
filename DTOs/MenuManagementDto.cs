namespace API_Cafe.DTOs
{
        // ── Categories ──────────────────────────────────────────────

        public record CategoryDto(
            Guid Id,
            string CategoryName,
            string? Description,
            string Color,
            int DisplayOrder,
            bool IsActive,
            int ItemCount
        );

        public record CreateCategoryRequest(
            string CategoryName,
            string? Description,
            string Color,
            int DisplayOrder,
            bool IsActive
        );

        public record UpdateCategoryRequest(
            string CategoryName,
            string? Description,
            string Color,
            int DisplayOrder,
            bool IsActive
        );

        // ── Menu Items ───────────────────────────────────────────────

        public record MenuItemDtos(
            Guid Id,
            Guid CategoryId,
            string CategoryName,
            string Name,
            string? Description,
            decimal Price,
            decimal Cost,
            decimal Margin,
            int PreparationTime,
            bool IsAvailable,
            string AvailableFrom,
            string AvailableUntil,
            string? ImageBase64,
            string? ImageMimeType,
            int DisplayOrder
        );

        public record CreateMenuItemRequest(
            Guid CategoryId,
            string Name,
            string? Description,
            decimal Price,
            decimal Cost,
            int PreparationTime,
            bool IsAvailable,
            string AvailableFrom,
            string AvailableUntil,
            string? ImageBase64,
            string? ImageMimeType,
            int DisplayOrder,
            List<Guid>? CustomizationIds,
            List<Guid>? AddonIds
        );

        public record UpdateMenuItemRequest(
            Guid CategoryId,
            string Name,
            string? Description,
            decimal Price,
            decimal Cost,
            int PreparationTime,
            bool IsAvailable,
            string AvailableFrom,
            string AvailableUntil,
            string? ImageBase64,
            string? ImageMimeType,
            int DisplayOrder,
            List<Guid>? CustomizationIds,
            List<Guid>? AddonIds
        );

        public record ToggleAvailabilityRequest(bool IsAvailable);

        public record UpdatePriceRequest(decimal Price, decimal Cost);

        // ── Customizations ───────────────────────────────────────────

        public record CustomizationDto(
            Guid Id,
            string Name,
            string Type,
            bool IsRequired,
            int DisplayOrder,
            List<CustomizationOptionDto> Options
        );

        public record CustomizationOptionDto(
            Guid Id,
            string OptionLabel,
            decimal PriceModifier,
            bool IsDefault,
            int DisplayOrder
        );

        public record CreateCustomizationRequest(
            string Name,
            string Type,
            bool IsRequired,
            int DisplayOrder,
            List<CreateCustomizationOptionRequest> Options
        );

        public record CreateCustomizationOptionRequest(
            string OptionLabel,
            decimal PriceModifier,
            bool IsDefault,
            int DisplayOrder
        );

        public record UpdateCustomizationRequest(
            string Name,
            string Type,
            bool IsRequired,
            int DisplayOrder,
            List<UpdateCustomizationOptionRequest> Options
        );

        public record UpdateCustomizationOptionRequest(
            Guid? Id,    // null = new option
            string OptionLabel,
            decimal PriceModifier,
            bool IsDefault,
            int DisplayOrder
        );

        // ── Add-ons ─────────────────────────────────────────────────

        public record AddonDto(
            Guid Id,
            string Name,
            string? Category,
            decimal Price,
            bool IsActive
        );

        public record CreateAddonRequest(
            string Name,
            string? Category,
            decimal Price,
            bool IsActive
        );

        public record UpdateAddonRequest(
            string Name,
            string? Category,
            decimal Price,
            bool IsActive
        );

    
}
