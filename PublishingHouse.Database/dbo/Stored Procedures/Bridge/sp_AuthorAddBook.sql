create procedure sp_AuthorAddBook
@AuthorId int,
@ProductId int
as
begin
	set nocount on;

	if not exists (select 1 from Author where AuthorId = @AuthorId and IsActive = 1)
	begin
		raiserror('Author does not exists or is inactive',16,1)
		return 1
	end

	if not exists (select 1 from Product where ProductId = @ProductId and IsActive = 1)
	begin
		raiserror('Product does not exists or is inactive',16,1)
		return 1
	end

	if exists (select 1 from AuthorProduct where AuthorId = @AuthorId and ProductId = @ProductId)
	begin
		raiserror('This book is already linked to this author',16,1)
		return 1
	end

	insert into AuthorProduct (AuthorId, ProductId)
	values (@AuthorId, @ProductId)

	return 0;
end