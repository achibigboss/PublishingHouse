create procedure sp_GenderDelete
@Id int
as
begin
	set nocount on;

	if not exists(select 1 from Gender where GenderId = @Id)
	begin
		raiserror('gender does not exists with this id',16,1)
		return 1
	end

	delete from Gender
	where GenderId = @Id

	return 0;
end