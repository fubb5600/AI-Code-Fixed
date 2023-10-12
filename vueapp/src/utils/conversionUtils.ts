export function displayNameForTableType(input: string): string {
    switch (input) {
        case 'true':
            return '使用中';
        case 'false':
            return '停用';  
        default:
            return ''; // 回傳空字串表示未知情況
    }
}

export function SignInNameForTableType(input: string): string[] {
    switch (input) {
        case '1':
            return ['已登錄', 'teal'];
        case '2':
            return ['未登錄', 'indigo'];
        case '3':
            return ['休假中', 'cyan'];
        case '4':
            return ['外勤', 'orange'];
        default:
            return []; // 回傳空字串表示未知情況
    }
}