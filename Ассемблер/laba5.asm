model small
.stack 400h
.data
strr db 'enter mark ', 0dh, 0ah, '$'
str2 db 'excellent$'
str3 db 'good$'
str4 db 'normal$'
str5 db 'bad$'
str6 db 'incorrect$'
 x dw ?

.code
start:




mov ax, @data
mov ds, ax
xor ax, ax


lea dx, strr
mov ah, 09h
int 21h     ;vivod strr



call Input


mov cx,100
cmp cx, ax
jg mis     ;esli cx > 100 perehod k mis
jl step1      ;esli < k step 1


step1:
mov cx, 90
cmp cx, ax
jge good     ;>90 - good  <step2
jl step2


  good:
  lea dx, str2     ;vivod str2
  mov ah, 09h
  int 21h
  jmp Ex


step2:
mov cx, 70
cmp cx,ax
jge horosho
jl step3


  horosho:
  lea dx, str3
  mov ah, 09h
  int 21h
  jmp Ex


step3:
mov cx, 50
cmp cx,ax
jge normlno
jl ploxo

  normlno:
  lea dx, str4
  mov ah, 09h
  int 21h
  jmp Ex

  ploxo:
  lea dx, str5
  mov ah, 09h
  int 21h
  jmp Ex

mis:
lea dx, str6
mov ah, 09h
int 21h

Ex:
mov ah, 4ch
int 21h

Input proc
xor dx, dx
mov ah, 01h
int 21h     
sub al, 30h     ; al - first num
mov ah, 0     ; rasshirenie do word
mov bx, 10
mov cx, ax   ; cx - first num


ll:      ;vvod chisla
mov ah, 01h
int 21h     ;prerivanie dla vvoda
cmp al, 0dh
je Endl     ;esli al = Enter perehod k Endl
sub al, 30h
cbw      ; bait v slovo rasshirya al do ax s uchotom znaka
xchg ax, cx     ; zamena ax na cx
mul bx     ;bx * 10
add cx, ax
jmp ll      ;k nachalu cikla ll 


Endl: 
ret


Input endp
end start