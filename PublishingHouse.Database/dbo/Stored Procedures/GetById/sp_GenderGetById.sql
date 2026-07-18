create procedure sp_GenderGetById
@GenderId int
as
begin
	set nocount on;

	if not exists(select 1 from Gender where GenderId = @GenderId)
	begin
		raiserror('Gender with such Id not added',16,1)
		return 1
	end

	select *
	from Gender
	where GenderId = @GenderId

	return 0;
end