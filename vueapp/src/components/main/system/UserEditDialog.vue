<template>
    <v-dialog v-model="dialogVisible" max-width="800px" persistent>
        <v-card class="mx-auto" elevation="8" rounded="lg">
            <v-toolbar color="secondary" :title=formTitle></v-toolbar>
            <v-card-text>
                <v-form ref="registerFormRef">
                    <v-container>
                        <v-row>
                            <v-col cols="12" sm="6">
                                <div class="text-subtitle-1 text-medium-emphasis">姓名</div>
                                <v-text-field v-model="registerForm.UserName"
                                              :readonly="loading"
                                              :rules="rules.required"
                                              density="compact"
                                              placeholder="請填寫中文全名"
                                              prepend-inner-icon="mdi-account"
                                              variant="outlined" clearable>
                                </v-text-field>
                                <div class="text-subtitle-1 text-medium-emphasis">身分證字號</div>
                                <v-text-field v-model="registerForm.IDNo"
                                              :readonly="loading"
                                              :rules="rules.required"
                                              density="compact"
                                              placeholder="請填寫ID"
                                              prepend-inner-icon="mdi-credit-card"
                                              variant="outlined" clearable>
                                </v-text-field>
                                <div class="text-subtitle-1 text-medium-emphasis">帳號</div>
                                <v-text-field v-model="registerForm.Account"
                                              :readonly="loading"
                                              :rules="rules.required"
                                              density="compact"
                                              placeholder="請填寫Email"
                                              prepend-inner-icon="mdi-account-plus"
                                              variant="outlined" clearable>
                                </v-text-field>
                                <div class="text-subtitle-1 text-medium-emphasis">到職日</div>
                                <v-text-field v-model="registerForm.OnBoardDate"
                                              :readonly="loading"
                                              :rules="rules.required"
                                              density="compact"
                                              placeholder="請填寫到職日"
                                              prepend-inner-icon="mdi-calendar"
                                              type="date"
                                              variant="outlined" clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="12" sm="6">
                                <div class="text-subtitle-1 text-medium-emphasis">英文名字</div>
                                <v-text-field v-model="registerForm.EnglishName"
                                              :readonly="loading"
                                              :rules="rules.required"
                                              density="compact"
                                              placeholder="請填寫英文名"
                                              prepend-inner-icon="mdi-alphabetical"
                                              variant="outlined" clearable>
                                </v-text-field>
                                <div class="text-subtitle-1 text-medium-emphasis">電話</div>
                                <v-text-field v-model="registerForm.Tel"
                                              :readonly="loading"
                                              density="compact"
                                              placeholder="請填寫連絡電話"
                                              prepend-inner-icon="mdi-phone"
                                              variant="outlined" clearable>
                                </v-text-field>
                                <div class="text-subtitle-1 text-medium-emphasis">密碼</div>
                                <v-text-field v-model="registerForm.Password"
                                              :readonly="loading"
                                              :rules="rules.required"
                                              :append-inner-icon="visible ? 'mdi-eye-off' : 'mdi-eye'"
                                              :type="visible ? 'text' : 'password'"
                                              density="compact"
                                              prepend-inner-icon="mdi-lock-outline"
                                              variant="outlined"
                                              @click:append-inner="visible = !visible"
                                              placeholder="請填寫密碼"
                                              clearable>
                                </v-text-field>
                                <div class="text-subtitle-1 text-medium-emphasis">權限</div>
                                <v-select v-model="registerForm.Permissions"
                                          :rules="rules.required"
                                          :readonly="loading"
                                          :items="permissionItems"
                                          density="compact"
                                          variant="outlined"
                                          return-object
                                          clearable></v-select>
                            </v-col>
                        </v-row>
                        <v-row justify="end">
                            <v-btn class="me-3" variant="flat" :loading="loading" @click="save">儲存</v-btn>
                            <v-btn class="me-3" variant="outlined" @click="closeDialog">關閉</v-btn>
                        </v-row>
                    </v-container>
                </v-form>
            </v-card-text>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch, defineProps, defineEmits } from 'vue';
    import { post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type UserInfoViewModel, type UserInfo } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        userInfo: {
            type: Object as () => UserInfo | null,  
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();   

    const formTitle = ref('');
    const registerFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const visible = ref(false);
    const permissionItems = ref(['一般使用者', '系統管理者']);
    const registerForm = ref<UserInfoViewModel>({
        Id:0,
        UserName: '',
        EnglishName:'',
        IDNo: '',
        Tel: '',
        Account: '',
        Password: '',
        OnBoardDate: '',
        Permissions: '',
        Status: true,
    });


    watch(() => props.userInfo, (newVal) => {
        if (newVal !== null) {
            if (newVal.Id > 0) {
                formTitle.value = "編輯使用者";    
                newVal.OnBoardDate = formatDateToString(newVal.OnBoardDate,{ pattern: 'YYYY-MM-DD' }); //到職日格式轉換
                registerForm.value = newVal;                               
            }
            else {
                formTitle.value = "新增使用者";         
                registerForm.value = newVal;
                registerForm.value.Permissions = '請選擇權限'; //下拉選單預設文字
            }
        }
    });

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });       

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };

    const save = () => {
        if (props.userInfo?.Id === 0) {
            addData();            
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const valid = await registerFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/system/UserInfo';
        const data = registerForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                confirmResult(true);
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }

        loading.value = false;
    };

    const updateData = async () => {
        const valid = await registerFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/system/UserInfo';
        const data = registerForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
        loading.value = false;
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };   
</script>
