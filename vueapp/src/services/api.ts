import axios, { type AxiosResponse, AxiosError, type AxiosRequestConfig } from 'axios';

type HttpMethod = 'get' | 'post' | 'put' | 'delete';

type DataType = 'data' | 'params' | 'formData' | 'blob';

export interface ApiResponse<T> {
    StatusCode: number;
    Data: T | null;
    Message: string;
}

const handleRequest = async <T>(
    method: HttpMethod,
    url: string,
    data?: any,
    dataType?: DataType,
): Promise<ApiResponse<T>> => {
    try {
        // 定義一個請求配置對象，用於配置 Axios 請求
        const config: AxiosRequestConfig = {
            method: method,
            url: url,
        };

        if (data) {
            switch (dataType) {
                case 'data':
                    config.data = data;
                    break;
                case 'params':
                    config.params = data;
                    break;
                case 'formData':
                     //如果是檔案上傳，使用 FormData 來處理
                    const formData = new FormData();

                    const personalList = ['WorkExperience', 'FamilyBackground', 'AchievementExperience','SkillRecord','Certificate'];
                    for (const key in data) {
                        if (key === 'FormFilesDTO') {
                            // 如果 key 是 Files，表示為檔案，可能是陣列
                            const files = data[key];
                            if (files && typeof files === 'object' && 'Files' in files && Array.isArray(files.Files)) {
                                for (let i = 0; i < files.Files.length; i++) {
                                    formData.append(`${key}.Files`, files.Files[i]);
                                }
                            }
                        } else if (personalList.includes(key)) {
                            data[key].forEach((item: any, index: number) => {
                                Object.entries(item).forEach(([k, value]) => {
                                    if (value !== null && value !== undefined) {
                                        if (k === 'FormFilesDTO') {
                                            if (value && typeof value === 'object' && 'Files' in value) {
                                                if (Array.isArray(value.Files) && value.Files.length === 0) {
                                                    formData.append(`${key}[${index}].FormFilesDTO.Files`, value as any);
                                                } else if (Array.isArray(value.Files) && value.Files.length > 0) {
                                                    formData.append(`${key}[${index}].FormFilesDTO.Files`, value.Files[0]);
                                                }
                                            }
                                        }
                                        else {
                                            formData.append(`${key}[${index}].${k}`, value as string);
                                        }
                                    }
                                });
                            });
                        }
                        else {
                            formData.append(key, data[key] as string);
                        }
                    }

                    config.data = formData;
                    config.headers = {
                        'Content-Type': 'multipart/form-data',
                    };
                    break;
                case 'blob':
                    config.responseType = 'blob';
                    config.params = data;
                    break;          
            }
        }

        // 加入 JWT 驗證標頭
        try {
            const token = localStorage.getItem('jwtToken');
            if (token) {
                config.headers = {
                    ...(config.headers || {}),
                    Authorization: `Bearer ${token}`,
                };
            }
        } catch {}

        const response: AxiosResponse<ApiResponse<T>> = await axios.request(config);
        return response.data;
    } catch (error: any) {
        if (error.response) {
            // 處理錯誤回應的資料
            const axiosError = error as AxiosError<ApiResponse<any>>;
            const errorResponse = axiosError.response?.data;
            const statusCode = axiosError.response?.status;
            const errorData = errorResponse?.Data;
            const errorMessage = errorResponse?.Message;

            if (errorData) {
                throw new Error(errorData);
            } else if (errorMessage) {
                throw new Error(errorMessage);
            } else {
                switch (statusCode) {
                    case 400:
                        throw new Error("請求錯誤");
                    case 401:
                        throw new Error("未授權");
                    case 403:
                        throw new Error("禁止存取");
                    case 404:
                        throw new Error("找不到資源");
                    case 408:
                        throw new Error("操作逾時");
                    case 500:
                        throw new Error("內部伺服器錯誤");
                    default:
                        throw new Error("未知");
                }
            }
        } else if (error.request) {
            // 處理無回應的情況
            console.error('Network Request Error:', {
                request: error.request,
                config: error.config,
                code: error.code,
                message: error.message
            });
            throw new Error('網路連接失敗：伺服器沒有回應');
        } else {
            // 處理其他錯誤情況
            console.error('API Error Details:', {
                message: error.message,
                name: error.name,
                stack: error.stack,
                code: error.code,
                errno: error.errno,
                syscall: error.syscall,
                hostname: error.hostname,
                fullError: JSON.stringify(error, Object.getOwnPropertyNames(error))
            });
            
            // 嘗試提取更有意義的錯誤信息
            let errorMessage = '未知錯誤';
            if (error.code) {
                switch (error.code) {
                    case 'ECONNREFUSED':
                        errorMessage = '連接被拒絕：無法連接到伺服器';
                        break;
                    case 'ENOTFOUND':
                        errorMessage = '找不到伺服器：DNS 解析失敗';
                        break;
                    case 'ETIMEDOUT':
                        errorMessage = '連接逾時：伺服器回應時間過長';
                        break;
                    case 'ECONNRESET':
                        errorMessage = '連接重置：伺服器中斷了連接';
                        break;
                    default:
                        errorMessage = `網路錯誤 (${error.code}): ${error.message || '未知錯誤'}`;
                }
            } else if (error.message) {
                errorMessage = error.message;
            }
            
            throw new Error(errorMessage);
        }
    }
};

export const get = async <T>(url: string, data?: any, dataType?: DataType): Promise<ApiResponse<T>> => {
    return await handleRequest<T>('get', url, data, dataType ?? 'params');
};

export const post = async <T>(url: string, data?: any, dataType?: DataType): Promise<ApiResponse<T>> => {
    return await handleRequest<T>('post', url, data, dataType ?? 'data');
};

export const put = async <T>(url: string, data?: any, dataType?: DataType): Promise<ApiResponse<T>> => {
    return await handleRequest<T>('put', url, data, dataType ?? 'data');
};

export const del = async<T>(url: string, data?: any, dataType?: DataType): Promise<ApiResponse<T>> => {
    return await handleRequest<T>('delete', url, data, dataType ?? 'data');
};


