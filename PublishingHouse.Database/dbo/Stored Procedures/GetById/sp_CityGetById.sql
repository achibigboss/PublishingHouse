create procedure sp_CityGetById
@Id int
as
begin
	set nocount on;

	if not exists (select 1 from City where CityId = @Id)
	begin
		raiserror('City does not exists ',16,1)
		return 1
	end

	select *
	from City
	where CityId = @Id

	return 0;
end