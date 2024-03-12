export function displayNameForTableType(input: string): string {
    switch (input) {
        case 'true':
            return '啟用';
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
        //case '3':
        //    return ['休假中', 'cyan'];
        //case '4':
        //    return ['外勤', 'orange'];
        default:
            return []; // 回傳空字串表示未知情況
    }
}

export function CalendarForEventType(input: string): string {
    switch (input) {
        case 'blue':
            return '#01579b';
        case 'red':
            return '#E53935';
        case 'green':
            return '#009688';
        case 'orange':
            return '#FF5722';
        case 'gray':
            return '#546E7A';
        default:
            return ''; // 回傳空字串表示未知情況
    }
}

export function displayNameForApprovalType(input: string): string {
    switch (input) {
        case 'true':
            return '已審核';
        case 'false':
            return '未審核';
        default:
            return ''; // 回傳空字串表示未知情況
    }
}

export function displayNameForBenefitsType(input: string): string {
    switch (input) {
        case 'Income':
            return '收入';
        case 'Expense':
            return '支出';
        default:
            return '';
    }
}

export function checkPermission(role: number): boolean {
    switch (role) {
        case 1:
            return false;
        case 2:
            return false;
        case 3:
            return true;
        default:
            return true;
    }
}