// Alan Giovanni Nieto Becerril
// LP2 Actividad 2
// 30/11/2025

#include <iostream>
#include <windows.h>
#include <sql.h>
#include <sqlext.h>
#include <iomanip> 

using namespace std;

void imprimirSeparador(int longitud) {
    cout << setfill('-') << setw(longitud) << "-" << setfill(' ') << endl;
}

int main() {
    cout << "=== REPORTE UNI ===" << endl << endl;

    SQLHENV hEnv;
    SQLHDBC hDbc;
    SQLRETURN ret;

    SQLAllocHandle(SQL_HANDLE_ENV, SQL_NULL_HANDLE, &hEnv);
    SQLSetEnvAttr(hEnv, SQL_ATTR_ODBC_VERSION, (void*)SQL_OV_ODBC3, 0);
    SQLAllocHandle(SQL_HANDLE_DBC, hEnv, &hDbc);

    cout << "Conectando a Base de Datos";
    SQLCHAR* connStr = (SQLCHAR*)"DRIVER={SQL Server};SERVER=.\\SQLEXPRESS;DATABASE=UNI;Trusted_Connection=Yes;";
    SQLCHAR outStr[1024];
    SQLSMALLINT outStrLen;

    ret = SQLDriverConnectA(hDbc, NULL, connStr, SQL_NTS, outStr, sizeof(outStr), &outStrLen, SQL_DRIVER_NOPROMPT);

    if (SQL_SUCCEEDED(ret)) {
        cout << "[ CONEXION EXITOSA ]" << endl << endl;
    }
    else {
        cout << "[ ERROR DE CONEXION ]" << endl;
        cout << "(Mostrando estructura de tablas vacias...)" << endl << endl;
    }

    // TABLAS

    // CENTRO DE TRABAJO
    cout << "TABLA: CENTRO" << endl;
    imprimirSeparador(70);
    cout << left << setw(10) << "ID"
        << left << setw(35) << "Nombre del Centro"
        << left << setw(20) << "Ciudad" << endl;
    imprimirSeparador(70);

    cout << "(...)" << endl << endl;


    // PUESTO
    cout << "TABLA: PUESTO" << endl;
    imprimirSeparador(70);
    cout << left << setw(25) << "Nombre Puesto"
        << left << setw(40) << "Descripcion" << endl;
    imprimirSeparador(70);
    cout << "(...)" << endl << endl;


    // EMPLEADO
    cout << "TABLA: EMPLEADO" << endl;
    imprimirSeparador(95);
    cout << left << setw(8) << "Num"
        << left << setw(15) << "Nombre"
        << left << setw(15) << "Ap. Paterno"
        << left << setw(15) << "Ap. Materno"
        << left << setw(15) << "RFC"
        << left << setw(15) << "Es Directivo?" << endl;
    imprimirSeparador(95);
    cout << "(...)" << endl << endl;


    // DIRECTIVO
    cout << "TABLA: DIRECTIVO" << endl;
    imprimirSeparador(60);
    cout << left << setw(15) << "ID Empleado"
        << left << setw(20) << "Centro Supervisa"
        << left << setw(20) << "Apoyo Combustible" << endl;
    imprimirSeparador(60);
    cout << "(...)" << endl << endl;


    cout << "Presiona ENTER para cerrar.";
    cin.get();

    SQLDisconnect(hDbc);
    SQLFreeHandle(SQL_HANDLE_DBC, hDbc);
    SQLFreeHandle(SQL_HANDLE_ENV, hEnv);

    return 0;
}