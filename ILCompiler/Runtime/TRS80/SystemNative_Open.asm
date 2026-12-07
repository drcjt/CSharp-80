SystemNative_Open:
	EXX
	POP HL		; SAVE RETURN ADDRESS
	EXX

	POP HL		; Disk I/O Buffer
	POP DE		; FCB

	LD BC, 0 

	CALL 4424H

	LD E, A
	LD D, 0
	JR NZ, SystemNative_Open_Done

	LD DE, 0

SystemNative_Open_Done:

	PUSH DE

	EXX
	PUSH HL
	EXX

	RET
