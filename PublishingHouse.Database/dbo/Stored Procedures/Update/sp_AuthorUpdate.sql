create procedure sp_AuthorUpdate
@AuthorId int,
@FirstName nvarchar(50),
@LastName nvarchar(50),
@IdNumber char(11),
@BirthDay datetime = null, 
@PhoneNumber char(50),
@Email varchar(50)
as
begin
	set nocount on;

	if not exists (select 1 from Author where AuthorId = @AuthorId and IsActive = 1)
	begin
		raiserror('Author does not exists or is Inactive',16,1)
		return 1
	end

	update Author
	set FirstName = @FirstName,
		LastName = @LastName,
		IdNumber = @IdNumber,
		BirthDay = @BirthDay,
		PhoneNumber = @PhoneNumber,
		Email = @Email,
		UpdateDate = GETDATE()
	where AuthorId = @AuthorId and (
		FirstName != @FirstName or
		LastName != @LastName or
		IdNumber != @IdNumber or 
		BirthDay != @BirthDay or
		PhoneNumber != @PhoneNumber or
		Email != @Email);

	return 0;
end