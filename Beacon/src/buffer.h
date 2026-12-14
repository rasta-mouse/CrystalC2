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

/* buffer (p is for package? :)) IDK */
typedef struct {
	char * original;
	char * buffer;
	int    length;
	int    size;
} bufferp;

/*
 * Initialization APIs
 */
void   BufferAlloc(bufferp * data, int maxlen);
void   BufferParse(bufferp * data, char * src, int len);
void   BufferView(bufferp * src, bufferp * dst);

/*
 * Utility
 */
BOOL   BufferIsInit(bufferp * data);
void   BufferReset(bufferp * data);

/*
 * Free
 */
void   BufferFree(bufferp * data);

/*
 * Query APIs
 */
int    BufferLength(bufferp * data);
char * BufferData(bufferp * data, int * len);
int    BufferRemaining(bufferp * data);

/*
 * Get values
 */
char * BufferGetString(bufferp * data, int * len);
char * BufferGetPtr(bufferp * data, int len);
short  BufferGetShort(bufferp * data);
int    BufferGetInt(bufferp * data);

/*
 * Put values
 */
void   BufferPutString(bufferp * data, char * src, int len);
void   BufferPutShort(bufferp * data, short value);
void   BufferPutInt(bufferp * data, int value);
void   BufferPutPtr(bufferp * data, char * src, int len);
void   BufferPrintf(bufferp * data, char * fmt, ...);
