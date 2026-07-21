create procedure sp_ProductGetByIdWithAuthors
@Id int
as
begin
	set nocount on;

	if not exists (select 1 from Product where ProductId = @Id and IsActive = 1)
	begin
		raiserror('Product does not exists or is inactive',16,1)
		return 1
	end

	select *
	from Product
	where ProductId = @Id

	select a.*
	from Author a
	inner join AuthorProduct ap on ap.AuthorId = a.AuthorId
	where ap.ProductId = @Id and a.IsActive = 1

	return 0;
end