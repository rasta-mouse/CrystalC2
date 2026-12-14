#include <stdint.h>
#include <stdbool.h>
#include "buffer.h"

#if defined WIN_X64
#define IS_X64() true
#else
#define IS_X64() false
#endif

#define METADATA_FLAG_X86_SESSION 1
#define METADATA_FLAG_X86_SYSTEM  2
#define METADATA_FLAG_ELEVATED    4

#define METADATA_MAX_LEN 128
#define TASKS_MAX_RECV (1024 * 1024)

typedef struct {
    uint32_t sessionId;
    u_char metadata[METADATA_MAX_LEN];
    uint16_t szMetadata;
    bool running;
    uint32_t sleep;
    uint8_t jitter;
} beacon_state_t;

typedef void ( *TASK_DISPATCHER )( char* args, int len );

void go( );
uint32_t randomUint( );
void randomBytes( u_char* buffer, size_t szBuffer );
void generateMetadata( beacon_state_t* state );
bool checkin( beacon_state_t* state );
void handleDownstreamData( beacon_state_t* state, bufferp* buffer );
void dispatchTask( beacon_state_t* state, char* data, int szData );
bool isAdmin( );
void beaconPrintf( int type, char* fmt, ... );
void beaconOutput( int type, char* data, int szData );
