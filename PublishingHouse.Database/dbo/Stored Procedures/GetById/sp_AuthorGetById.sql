create procedure sp_AuthorGetById
@AuthorId int
as
begin
	set nocount on;

	if not exists (select 1 from Author where AuthorId = @AuthorId and IsActive = 1)
	begin
		raiserror('Author does not exists or is inactive',16,1)
		return 1
	end

	select *
	from Author
	where AuthorId = @AuthorId

	return 0;
end