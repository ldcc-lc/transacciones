using System.Data;
using Microsoft.Data.SqlClient;
using LDCC.Helper;
using LDCC.Repository.Interfaces;
using LDCC.Models.Movimiento.Entity;
using LDCC.Models.Movimiento.DTO;

namespace LDCC.Repository.Repositories;

public class MovimientoRepository : IMovimientoRepository
{
    private readonly IDatabaseManager _databaseManager;

    //INJECCION

    public MovimientoRepository(IDatabaseManager databaseManager)
    {
        _databaseManager = databaseManager;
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

    // INSERTAR TRANSFERENCIA

    public async Task<List<Movimiento>> InsertarTransferenciaAsync(TransferenciaRequest request)
    {
        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@IdCuentaOrigen", SqlDbType.Int){Value = request.IdCuentaOrigen},
            new SqlParameter("@IdCuentaDestino", SqlDbType.Int){Value = request.IdCuentaDestino},
            new SqlParameter("@Importe", SqlDbType.Decimal){Value = request.Importe}
        };

        DataTable dataTable = await _databaseManager.ExecuteStoredProcedureReturningDataAsync("dbo.usp_Cuentas_transaccion", parameters);

        if (dataTable.Rows.Count != 2)
        {
            throw new InvalidOperationException(
                "La transferencia debia devolver dos movimientos.");
        }

        var movimientos = new List<Movimiento>();

        foreach (DataRow row in dataTable.Rows)
        {
            var movimiento = new Movimiento
            {
                Id = Convert.ToInt32(row["Id"]),
                IdCuenta = Convert.ToInt32(row["IdCuenta"]),
                TipoMovimiento = Convert.ToChar(row["TipoMovimiento"]),
                Importe = Convert.ToDecimal(row["Importe"]),
                FechaMovimiento =
                    Convert.ToDateTime(row["FechaMovimiento"])
            };

            if (row["FechaModificacion"] != DBNull.Value)
            {
                movimiento.FechaModificacion =
                    Convert.ToDateTime(row["FechaModificacion"]);
            }

            movimientos.Add(movimiento);
        }

        return movimientos;
    }

    //CONSULTAR MOVIMIENTOS POR CUENTA
    public async Task <List<Movimiento>> ConsultarMovimientosAsync(int IdCuenta)
    {
        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@IdCuenta", SqlDbType.Int){Value = IdCuenta}
        };

        DataTable dataTable = await _databaseManager.ExecuteStoredProcedureReturningDataAsync("dbo.usp_Obtener_cuenta_movimientos", parameters);

        var movimientos = new List<Movimiento>();

        foreach (DataRow row in dataTable.Rows)
        {
            var movimiento = new Movimiento
            {
                Id = Convert.ToInt32(row["Id"]),
                IdCuenta = Convert.ToInt32(row["IdCuenta"]),
                TipoMovimiento = Convert.ToChar(row["TipoMovimiento"]),
                Importe = Convert.ToDecimal(row["Importe"]),
                FechaMovimiento =
                    Convert.ToDateTime(row["FechaMovimiento"])
            };

            if (row["FechaModificacion"] != DBNull.Value)
            {
                movimiento.FechaModificacion =
                    Convert.ToDateTime(row["FechaModificacion"]);
            }

            movimientos.Add(movimiento);
        }

        return movimientos;
    }

}