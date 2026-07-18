create procedure sp_ProductUpdate
@ProductId int,
@ProductName nvarchar(250),
@Annotation nvarchar(500),
@Isbn char(13),
@ReleaseDate datetime,
@PageCount int,
@Address Nvarchar(500)
as
begin
	set nocount on;

	if not exists (select 1 from Product where ProductId = @ProductId and IsActive =1)
	begin
		raiserror('product does not exists or is inactive',16,1)
		return 1
	end

	update Product
		set ProductName = @ProductName,
			Annotation = @Annotation,
			Isbn = @Isbn,
			ReleaseDate = @ReleaseDate,
			PageCount = @PageCount,
			Address = @Address,
			UpdateDate = GETDATE()
		where ProductId = @ProductId and (
			ProductName != @ProductName or
			Annotation != @Annotation or
			Isbn != @Isbn or
			ReleaseDate != @ReleaseDate or
			PageCount != @PageCount or
			Address != @Address)

	return 0;
end