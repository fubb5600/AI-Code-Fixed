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