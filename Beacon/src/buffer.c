/*
 * Copyright 2026 Raphael Mudge, Adversary Fan Fiction Writers Guild
 *
 * Redistribution and use in source and binary forms, with or without modification, are
 * permitted provided that the following conditions are met:
 *
 * 1. Redistributions of source code must retain the above copyright notice, this list of
 * conditions and the following disclaimer.
 *
 * 2. Redistributions in binary form must reproduce the above copyright notice, this list of
 * conditions and the following disclaimer in the documentation and/or other materials provided
 * with the distribution.
 *
 * 3. Neither the name of the copyright holder nor the names of its contributors may be used to
 * endorse or promote products derived from this software without specific prior written
 * permission.
 *
 * THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS Ã¢Â€ÂœAS ISÃ¢Â€Â� AND ANY EXPRESS
 * OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF
 * MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE
 * COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL,
 * EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF
 * SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION)
 * HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR
 * TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE,
 * EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
 */
#include <windows.h>
#include "buffer.h"

#define memset(dst, src, len) __stosb(( u_char* )( dst ), src, len );
#define memcpy(dst, src, len) __movsb(( u_char* )( dst ), ( u_char* )( src ), len );

DECLSPEC_IMPORT void* WINAPIV MSVCRT$malloc( size_t );
DECLSPEC_IMPORT void  WINAPIV MSVCRT$free( void* );
DECLSPEC_IMPORT int   WINAPIV MSVCRT$vsnprintf( char*, size_t, const char *, va_list );

BOOL BufferIsInit(bufferp * data) {
	return data->original != NULL;
}

void BufferParse(bufferp * data, char * src, int len) {
	data->original = src;
	data->buffer   = src;
	data->length   = 0;
	data->size     = len;
}

void BufferView(bufferp * src, bufferp * dst) {
	dst->original  = src->original;
	dst->buffer    = src->original;
	dst->length    = 0;
	dst->size      = src->length;
}

void BufferAlloc(bufferp * data, int maxlen) {
	data->original = MSVCRT$malloc( maxlen );
	BufferParse(data, data->original, maxlen);
}

void BufferReset(bufferp * data) {
	memset(data->original, 0, data->size);
	data->buffer   = data->original;
	data->length   = 0;
}

void BufferFree(bufferp * data) {
	memset(data->original, 0, data->size);
	MSVCRT$free(data->original);
	BufferParse(data, NULL, 0);
}

int BufferRemaining(bufferp * data) {
	return data->size - data->length;
}

int BufferLength(bufferp * data) {
	return data->length;
}

char * BufferData(bufferp * data, int * len) {
	if (len != NULL)
		*len = data->length;
	return data->original;
}

char * BufferGetString(bufferp * data, int * len) {
	*len = BufferGetInt(data);
	return BufferGetPtr(data, *len);
}

short BufferGetShort(bufferp * data) {
	short * result = (short *)BufferGetPtr(data, sizeof(short));
	return *result;
}

int BufferGetInt(bufferp * data) {
	int * result = (int *)BufferGetPtr(data, sizeof(int));
	return *result;
}

void BufferPrintf(bufferp * data, char * fmt, ...) {
	int    len;
	va_list args;

	/* figure out the length of our buffer */
	va_start(args, fmt);
	len  = MSVCRT$vsnprintf(NULL, 0, fmt, args);
	va_end(args);

	if (len < 0)
		return;

	/* Pull space from our buffer object.
	 * We ask for len + 1 to ensure space for the null terminator,
	 * but we will manually backtrack the buffer pointer below so
	 * subsequent calls append correctly. */
	char * dst = BufferGetPtr(data, len + 1);
	if (dst == NULL)
		return;

	/* format everything directly into our buffer */
	va_start(args, fmt);
	MSVCRT$vsnprintf(dst, len + 1, fmt, args);
	va_end(args);

	/* Backtrack by 1 byte so the next write overwrites the null terminator.
	 * This allows sequential BufferPrintf calls to cleanly concatenate. */
	data->buffer -= 1;
	data->length -= 1;
}

void BufferPutString(bufferp * data, char * src, int len) {
	BufferPutInt(data, len);
	BufferPutPtr(data, src, len);
}

void BufferPutShort(bufferp * data, short value) {
	short * result = (short *)BufferGetPtr(data, sizeof(short));
	*result = value;
}

void BufferPutInt(bufferp * data, int value) {
	int * result = (int *)BufferGetPtr(data, sizeof(int));
	*result = value;
}

void BufferPutPtr(bufferp * data, char * src, int len) {
	if (len == 0)
		return;

	char * dst = BufferGetPtr(data, len);
	memcpy(dst, src, len);
}

char * BufferGetPtr(bufferp * data, int len) {
	if (len < 0 || (data->length + len) > data->size)
		return NULL;

	char * result = data->buffer;
	data->buffer += len;
	data->length += len;
	return result;
}
