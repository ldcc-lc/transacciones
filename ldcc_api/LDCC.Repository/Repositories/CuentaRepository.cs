using System.Data;
using Microsoft.Data.SqlClient;
using LDCC.Helper;
using LDCC.Repository.Interfaces;
using LDCC.Models.Cuenta.Entity;
using LDCC.Models.Movimiento.Entity;
using LDCC.Models.Cuenta.DTO;

namespace LDCC.Repository.Repositories;

public class CuentaRepository : ICuentaRepository
{
    private readonly IDatabaseManager _databaseManager;

    //INJECCION

    public CuentaRepository(IDatabaseManager databaseManager)
    {
        _databaseManager = databaseManager;
    }

    //CONSULTA OBTENER LISTADO DE CUENTAS CON SALDOS

    public async Task<List<Cuenta>> ObtenerCuentasConSaldosAsync()
    {
        var parameters = new List<SqlParameter>();

        DataTable dataTable =
            await _databaseManager.ExecuteStoredProcedureReturningDataAsync(
                "dbo.usp_Cuenta_obtener_saldos",
                parameters);

        var cuentas = new List<Cuenta>();

        foreach (DataRow row in dataTable.Rows)
        {
            var cuenta = new Cuenta
            {
                Id = Convert.ToInt32(row["Id"]),
                IdMoneda = Convert.ToInt32(row["IdMoneda"]),
                NumeroCuenta = Convert.ToString(row["NumeroCuenta"]) ?? string.Empty,
                TipoCuenta = Convert.ToString(row["TipoCuenta"]) ?? string.Empty,
                Nombre = Convert.ToString(row["Nombre"]) ?? string.Empty,
                Saldo = Convert.ToDecimal(row["Saldo"]),
                CodigoMoneda = Convert.ToString(row["CodigoMoneda"]) ?? string.Empty,
                NombreMoneda = Convert.ToString(row["NombreMoneda"]) ?? string.Empty,
                FechaCreacion = Convert.ToDateTime(row["FechaCreacion"])
            };

            if (row["FechaModificacion"] != DBNull.Value)
            {
                cuenta.FechaModificacion =
                    Convert.ToDateTime(row["FechaModificacion"]);
            }

            cuentas.Add(cuenta);
        }

        return cuentas;
    }

    // CREAR CUENTA
    public async Task<Cuenta> CrearCuentaAsync(CrearCuentaRequest request)
    {
        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@NumeroCuenta", SqlDbType.NVarChar,14){Value=request.NumeroCuenta},
            new SqlParameter("@TipoCuenta", SqlDbType.Char, 3){Value = request.TipoCuenta},
            new SqlParameter("@Nombre", SqlDbType.NVarChar, 40){Value = request.Nombre},
            new SqlParameter("@IdMoneda", SqlDbType.Int){Value = request.IdMoneda}
        };
        DataTable dataTable = await _databaseManager.ExecuteStoredProcedureReturningDataAsync("dbo.usp_Cuenta_Crear",parameters);

        if (dataTable.Rows.Count == 0)
        {
            throw new InvalidOperationException(
                "El procedimiento no devolvió la cuenta creada.");
        }

        DataRow row = dataTable.Rows[0];
        var cuenta = new Cuenta
        {
            Id = Convert.ToInt32(row["Id"]),
            IdMoneda = Convert.ToInt32(row["IdMoneda"]),
            NumeroCuenta = Convert.ToString(row["NumeroCuenta"]) ?? string.Empty,
            TipoCuenta = Convert.ToString(row["TipoCuenta"]) ?? string.Empty,
            Nombre = Convert.ToString(row["Nombre"]) ?? string.Empty,
            Saldo = Convert.ToDecimal(row["Saldo"]),
            CodigoMoneda = Convert.ToString(row["CodigoMoneda"]) ?? string.Empty,
            NombreMoneda = Convert.ToString(row["NombreMoneda"]) ?? string.Empty,
            FechaCreacion = Convert.ToDateTime(row["FechaCreacion"])
        };

        if (row["FechaModificacion"] != DBNull.Value)
        {
            cuenta.FechaModificacion =
                Convert.ToDateTime(row["FechaModificacion"]);
        }

        return cuenta;
    }

    // INSERTAR DEPOSITO
    public async Task<Movimiento> InsertarDepositoAsync(DepositoRequest request)
    {
        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@IdCuenta", SqlDbType.Int){Value = request.IdCuenta},
            new SqlParameter("@TipoMovimiento", SqlDbType.Char,1){Value = "A"},
            new SqlParameter("@Importe", SqlDbType.Decimal){Value = request.Importe}
        };
        DataTable dataTable = await _databaseManager.ExecuteStoredProcedureReturningDataAsync("dbo.usp_Cuenta_Depositar", parameters);

        if (dataTable.Rows.Count == 0)
        {
            throw new InvalidOperationException(
                "El procedimiento no devolvio informacion del movimiento realizado.");
        }

        DataRow row = dataTable.Rows[0];
        var DepositoMovimiento = new Movimiento
        {
            Id = Convert.ToInt32(row["Id"]),
            IdCuenta = Convert.ToInt32(row["IdCuenta"]),
            TipoMovimiento = Convert.ToChar(row["TipoMovimiento"]),
            Importe = Convert.ToDecimal(row["Importe"]),
            FechaMovimiento = Convert.ToDateTime(row["FechaMovimiento"])
        };

        if (row["FechaModificacion"] != DBNull.Value)
        {
            DepositoMovimiento.FechaModificacion =
                Convert.ToDateTime(row["FechaModificacion"]);
        }

        return DepositoMovimiento;
    }

    // INSERTAR RETIRO
    public async Task<Movimiento> InsertarRetiroAsync(RetiroRequest request)
    {
        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@IdCuenta", SqlDbType.Int){Value = request.IdCuenta},
            new SqlParameter("@TipoMovimiento", SqlDbType.Char,1){Value = "D"},
            new SqlParameter("@Importe", SqlDbType.Decimal){Value = request.Importe}
        };
        DataTable dataTable = await _databaseManager.ExecuteStoredProcedureReturningDataAsync("dbo.usp_Cuenta_Retirar", parameters);

        if (dataTable.Rows.Count == 0)
        {
            throw new InvalidOperationException(
                "El procedimiento no devolvio informacion del movimiento realizado.");
        }

        DataRow row = dataTable.Rows[0];
        var RetiroMovimiento = new Movimiento
        {
            Id = Convert.ToInt32(row["Id"]),
            IdCuenta = Convert.ToInt32(row["IdCuenta"]),
            TipoMovimiento = Convert.ToChar(row["TipoMovimiento"]),
            Importe = Convert.ToDecimal(row["Importe"]),
            FechaMovimiento = Convert.ToDateTime(row["FechaMovimiento"])
        };

        if (row["FechaModificacion"] != DBNull.Value)
        {
            RetiroMovimiento.FechaModificacion =
                Convert.ToDateTime(row["FechaModificacion"]);
        }

        return RetiroMovimiento;
    }
}