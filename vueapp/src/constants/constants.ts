export const RULES = {
    required: [(value: any) => !!value || "此欄位必填"],
    required2: [(value: any) => value.length <= 30 || 'Max 30 characters'],
    required3: [(value: any) => !value || new Date(value) >= new Date() || '截止日期不得小於當日'],
    required4: [(value: any) => !/[^\d+$]/.test(value) && parseInt(value) > 0 || '必須是整數，且不能小於等於0'],
    validateFile: [(value: any) => value.length > 0 || "請上傳檔案"],
    maxLength: [(value: any) => !value || value.length <= 10 || '最多10個字元']
};