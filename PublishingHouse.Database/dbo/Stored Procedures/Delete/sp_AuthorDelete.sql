create procedure sp_AuthorDelete
@AuthorId int
as
begin
	set nocount on

	if not exists(select 1 from Author where AuthorId = @AuthorId and IsActive = 1)
	begin
		raiserror('Author does not exists',16,1)
		return 1;
	end

	update Author
		set IsActive = 0,
			UpdateDate = GETDATE()
	where AuthorId = @AuthorId

	return 0
end