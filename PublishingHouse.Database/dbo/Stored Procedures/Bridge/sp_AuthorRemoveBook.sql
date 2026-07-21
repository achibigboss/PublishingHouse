create procedure sp_AuthorRemoveBook
@AuthorId int,
@ProductId int
as
begin
	set nocount on;

	if not exists (select 1 from AuthorProduct where AuthorId = @AuthorId and ProductId = @ProductId)
	begin
		raiserror('This book is not linked to this author',16,1)
		return 1
	end

	delete from AuthorProduct
	where AuthorId = @AuthorId and ProductId = @ProductId

	return 0;
end