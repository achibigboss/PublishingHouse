create procedure sp_AuthorInsert
@FirstName nvarchar(50),
@LastName nvarchar(50),
@GenderId int,
@IdNumber char(11),
@BirthDay datetime,
@Cityid int,
@CountryId int,
@PhoneNumber char(50),
@Email varchar(50),
@AuthorId int output
as
begin
	set nocount on;

	insert into Author (FirstName,LastName,GenderId,IdNumber,BirthDay,Cityid,CountryId,PhoneNumber,Email)
	values (@FirstName,@LastName,@GenderId,@IdNumber,@BirthDay,@Cityid,@CountryId,@PhoneNumber,@Email)

	set @AuthorId = SCOPE_IDENTITY();
	return 0;
end