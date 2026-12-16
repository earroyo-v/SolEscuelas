USE ELEKTRA
GO
CREATE PROCEDURE sp_Profesores_CRUD
@Accion VARCHAR(50),
@Nombre VARCHAR(50) = NULL,
@Apellido VARCHAR(100) = NULL,
@IdEscuela INT = NULL,
@UUID VARCHAR(100) = NULL
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @TablaTemporal TABLE (
			IdProfesor INT
		);
	IF @Accion = 'INSERT'
	BEGIN
		IF @Nombre = ''
		BEGIN			
			THROW 50001, 'El Nombre no puede estar vacio', 1;
		END
		IF @Apellido = ''
		BEGIN			
			THROW 50002, 'El Apellido no puede estar vacio', 2;
		END
		--VALIDAR SI LA ESCUELA EXISTA		
		IF NOT EXISTS (SELECT TOP 1 1 FROM Escuelas WHERE Id = @IdEscuela)
		BEGIN			
			THROW 50003, 'La Escuela ingresada no existe', 3;
		END
		
		INSERT INTO Profesores(Nombre,Apellido,IdEscuela,UUID) 
		OUTPUT INSERTED.Id INTO @TablaTemporal
		VALUES (@Nombre,@Apellido,@IdEscuela,@UUID)

		SELECT
			P.*,
			E.Nombre AS NombreEscuela,
			E.UUID AS UuidEscuela
		FROM Profesores P
		JOIN Escuelas E ON P.IdEscuela = E.Id
		WHERE P.Id = (SELECT IdProfesor FROM @TablaTemporal)
	END

	ELSE IF @Accion = 'GET_ALL'
	BEGIN
		SELECT
			P.*,
			E.Nombre AS NombreEscuela,
			E.UUID AS UuidEscuela
		FROM Profesores P
		JOIN Escuelas E ON P.IdEscuela = E.Id
	END

	ELSE IF @Accion = 'GET_UUID'
	BEGIN
		SELECT
			P.*,
			E.Nombre AS NombreEscuela,
			E.UUID AS UuidEscuela
		FROM Profesores P
		JOIN Escuelas E ON P.IdEscuela = E.Id
		WHERE P.UUID = @UUID
	END

	ELSE IF @Accion = 'GET_CUSTOM'
	BEGIN
		SELECT
			P.*,
			E.Nombre AS NombreEscuela,
			E.UUID AS UuidEscuela
		FROM Profesores P
		JOIN Escuelas E ON P.IdEscuela = E.Id
		WHERE 
		(@Nombre IS NOT NULL AND @Nombre <> '' AND P.Nombre LIKE '%' + @Nombre + '%')
		OR
		(@Apellido IS NOT NULL AND @Apellido <> '' AND P.Apellido LIKE '%' + @Apellido + '%');
	END

	ELSE IF @Accion = 'UPDATE'
	BEGIN
		IF NOT EXISTS(SELECT 1 FROM Profesores WHERE UUID = @UUID)
		BEGIN
			THROW 50004, 'No existe el profesor', 4;			
		END

		IF @Nombre = ''
		BEGIN			
			THROW 50001, 'El Nombre no puede estar vacio', 1;
		END

		IF @Apellido = ''
		BEGIN			
			THROW 50002, 'El Apellido no puede estar vacio', 2;
		END

		IF NOT EXISTS (SELECT TOP 1 1 FROM Escuelas WHERE Id = @IdEscuela)
		BEGIN			
			THROW 50003, 'La Escuela ingresada no existe', 3;
		END

		UPDATE Profesores SET Nombre = @Nombre, Apellido = @Apellido, IdEscuela = @IdEscuela
		OUTPUT INSERTED.Id INTO @TablaTemporal
		WHERE UUID = @UUID

		SELECT
			P.*,
			E.Nombre AS NombreEscuela,
			E.UUID AS UuidEscuela
		FROM Profesores P
		JOIN Escuelas E ON P.IdEscuela = E.Id
		WHERE P.Id = (SELECT IdProfesor FROM @TablaTemporal)
	END

	ELSE IF @Accion = 'UPDATE_NAME'
	BEGIN
		IF NOT EXISTS(SELECT 1 FROM Profesores WHERE UUID = @UUID)
		BEGIN
			THROW 50002, 'No existe el profesor', 1;			
		END

		IF @Nombre = ''
		BEGIN			
			THROW 50001, 'El Nombre no puede estar vacio', 2;
		END
		
		UPDATE Profesores SET Nombre = @Nombre 
		OUTPUT INSERTED.Id INTO @TablaTemporal
		WHERE UUID = @UUID

		SELECT
			P.*,
			E.Nombre AS NombreEscuela,
			E.UUID AS UuidEscuela
		FROM Profesores P
		JOIN Escuelas E ON P.IdEscuela = E.Id
		WHERE P.Id = (SELECT IdProfesor FROM @TablaTemporal)
	END

	ELSE IF @Accion = 'UPDATE_SUB'
	BEGIN
		IF NOT EXISTS(SELECT 1 FROM Profesores WHERE UUID = @UUID)
		BEGIN
			THROW 50002, 'No existe el profesor', 1;			
		END

		IF @Apellido = ''
		BEGIN			
			THROW 50002, 'El Apellido no puede estar vacio', 2;
		END

		UPDATE Profesores SET Apellido = @Apellido 
		OUTPUT INSERTED.Id INTO @TablaTemporal
		WHERE UUID = @UUID

		SELECT
			P.*,
			E.Nombre AS NombreEscuela,
			E.UUID AS UuidEscuela
		FROM Profesores P
		JOIN Escuelas E ON P.IdEscuela = E.Id
		WHERE P.Id = (SELECT IdProfesor FROM @TablaTemporal)
	END

	ELSE IF @Accion = 'UPDATE_ESC'
	BEGIN
		IF NOT EXISTS(SELECT 1 FROM Profesores WHERE UUID = @UUID)
		BEGIN
			THROW 50002, 'No existe el profesor', 1;			
		END

		IF NOT EXISTS (SELECT TOP 1 1 FROM Escuelas WHERE Id = @IdEscuela)
		BEGIN			
			THROW 50003, 'La Escuela ingresada no existe', 2;
		END

		UPDATE Profesores SET IdEscuela = @IdEscuela 
		OUTPUT INSERTED.Id INTO @TablaTemporal
		WHERE UUID = @UUID

		SELECT
			P.*,
			E.Nombre AS NombreEscuela,
			E.UUID AS UuidEscuela
		FROM Profesores P
		JOIN Escuelas E ON P.IdEscuela = E.Id
		WHERE P.Id = (SELECT IdProfesor FROM @TablaTemporal)
	END

	ELSE IF @Accion = 'DELETE'
	BEGIN
		IF NOT EXISTS(SELECT 1 FROM Profesores WHERE UUID = @UUID)
		BEGIN
			THROW 50002, 'No existe el profesor', 1;			
		END
		DECLARE @TablaTemporalDelete TABLE (
			Id INT,
			Nombre VARCHAR(50),
			Apellido VARCHAR(50),
			IdEscuela INT,
			UUID UNIQUEIDENTIFIER
		);

		DELETE FROM Profesores
		OUTPUT
			DELETED.* 
		INTO @TablaTemporalDelete
		WHERE UUID = @UUID;

		SELECT
			P.*,
			E.Nombre AS NombreEscuela,
			E.UUID AS UuidEscuela
		FROM @TablaTemporalDelete P
		JOIN Escuelas E ON P.IdEscuela = E.Id;
	END

	ELSE
	BEGIN
		THROW 50005, 'Accion no valida', 1;
	END

END