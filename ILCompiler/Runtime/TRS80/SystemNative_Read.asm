SystemNative_Read:
	POP HL		; SAVE RETURN ADDRESS

	POP DE		; FCB

	CALL 0013H

	LD E, A
	LD D, 0
	LD BC, 0

	JR Z, SystemNative_Read_Success

	LD BC, 0xFFFF	; Return -1 if failed to read
	LD DE, 0xFFFF

SystemNative_Read_Success:

	PUSH BC
	PUSH DE

	JP (HL)
