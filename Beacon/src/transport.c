#include <winsock2.h>
#include <windows.h>

DECLSPEC_IMPORT int     WSAAPI WS2_32$WSAStartup( WORD, LPWSADATA );
DECLSPEC_IMPORT u_long  WSAAPI WS2_32$inet_addr( const char* );
DECLSPEC_IMPORT u_short WSAAPI WS2_32$htons( u_short );
DECLSPEC_IMPORT SOCKET  WSAAPI WS2_32$socket( int, int, int );
DECLSPEC_IMPORT int     WSAAPI WS2_32$connect( SOCKET, const struct sockaddr*, int );
DECLSPEC_IMPORT int     WSAAPI WS2_32$send( SOCKET, const char*, int, int );
DECLSPEC_IMPORT int     WSAAPI WS2_32$recv( SOCKET, char*, int, int );
DECLSPEC_IMPORT int     WSAAPI WS2_32$closesocket( SOCKET );
DECLSPEC_IMPORT int     WSAAPI WS2_32$WSACleanup( );

char    gServer[56] = { 1 };
u_short gPort       = 65535;
SOCKET  gSocket     = INVALID_SOCKET;

bool transportInit( )
{
    WORD version = MAKEWORD( 2, 2 );   
    WSADATA wsaData;

    int result = WS2_32$WSAStartup( version, &wsaData );
    
    if ( result != 0 ) {
        return false;
    }    
        
    struct sockaddr_in sock;
    
    sock.sin_family      = AF_INET;
    sock.sin_addr.s_addr = WS2_32$inet_addr( gServer );
    sock.sin_port        = WS2_32$htons( gPort );
    gSocket              = WS2_32$socket( AF_INET, SOCK_STREAM, 0 );
    
    if ( gSocket == INVALID_SOCKET )
    {
        WS2_32$WSACleanup( );
        return false;
    }

    if ( WS2_32$connect( gSocket, ( struct sockaddr* )( &sock ), sizeof(sock)) )
    {
        WS2_32$closesocket( gSocket );
        WS2_32$WSACleanup( );
        
        return false;
    }

    return true;
}

int transportGo( const char* sendBuffer, int szSendBuffer, char* recvBuffer, int szRecvBuffer )
{
    /* send the outbound buffer first */
    int totalSent  = 0;

    while ( totalSent < szSendBuffer )
    {
        int sent = WS2_32$send( gSocket, sendBuffer + totalSent, szSendBuffer - totalSent, 0 );
        
        if ( sent <= 0 ) {
            return SOCKET_ERROR;
        }
            
        totalSent += sent;
    }


    /* bail if we weren't given a recv buffer */
    if ( szRecvBuffer == 0 ) {
        return 0;
    }
    
    /* read data len */
    if ( WS2_32$recv( gSocket, recvBuffer, 4, 0 ) <= 0 ) {
        return SOCKET_ERROR;
    }

    int dataLength = *( int* )( recvBuffer );

    /* szRecvBuffer must be big enough */
    if ( dataLength > szRecvBuffer ) {
        return SOCKET_ERROR;
    }

    /* read data */
    int totalRecvd = 0;

    while ( totalRecvd < dataLength )
    {
        int recvd = WS2_32$recv( gSocket, recvBuffer + totalRecvd, dataLength - totalRecvd, 0 );
        // note we clobber the length value here
        
        if ( recvd <= 0 ) {
            return SOCKET_ERROR;
        }
        
        totalRecvd += recvd;
    }

    /* return total amount of data in the buffer */
    return totalRecvd;
}

void transportClose( )
{
    WS2_32$closesocket( gSocket );
    WS2_32$WSACleanup( );
}
