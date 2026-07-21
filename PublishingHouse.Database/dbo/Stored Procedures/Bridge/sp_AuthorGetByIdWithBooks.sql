create procedure sp_AuthorGetByIdWithBooks
@Id int
as
begin
	set nocount on;

	if not exists (select 1 from Author where AuthorId = @Id and IsActive = 1)
	begin
		raiserror('Author does not exists or is inactive',16,1)
		return 1
	end

	select *
	from Author
	where AuthorId = @Id

	select p.*
	from Product p
	inner join AuthorProduct ap on ap.ProductId = p.ProductId
	where ap.AuthorId = @Id and p.IsActive = 1

	return 0;
end