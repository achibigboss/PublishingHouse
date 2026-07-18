create procedure sp_CityDelete
@Id int
as
begin
	set nocount on;

	if not exists(select 1 from City where CityId = @Id)
	begin
		raiserror('city does not exists',16,1)
		return 1
	end
		
	delete from City
	where CityId = @Id

	return 0
end