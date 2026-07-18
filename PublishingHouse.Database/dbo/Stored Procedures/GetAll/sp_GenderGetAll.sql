create procedure sp_GenderGetAll
as
begin
	set nocount on;

	select *
	from Gender

	return 0;
end