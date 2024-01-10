<template>
    <v-dialog v-model="dialogVisible" max-width="600" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <v-form ref="registerFormRef">
                    <v-container>
                        <v-row justify="center">
                            <v-col cols="6">
                                <div class="font-weight-medium">姓名</div>
                                <v-text-field v-model="registerForm.UserName"
                                              :rules="rules.required"
                                              placeholder="請填寫中文全名"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">英文名字</div>
                                <v-text-field v-model="registerForm.EnglishName"
                                              :rules="rules.required"
                                              placeholder="請填寫英文名"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">帳號</div>
                                <v-text-field v-model="registerForm.Account"
                                              :rules="rules.required"
                                              placeholder="請填寫Email"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">密碼</div>
                                <v-text-field v-model="registerForm.Password"
                                              :rules="rules.required"
                                              :append-inner-icon="visible ? 'mdi-eye-off' : 'mdi-eye'"
                                              :type="visible ? 'text' : 'password'"
                                              @click:append-inner="visible = !visible"
                                              placeholder="請填寫密碼"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">身分證字號</div>
                                <v-text-field v-model="registerForm.IDNo"
                                              :rules="rules.required"
                                              placeholder="請填寫ID"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">電話</div>
                                <v-text-field v-model="registerForm.Tel"
                                              placeholder="請填寫連絡電話"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="12">
                                <div class="font-weight-medium">到職日</div>
                                <v-text-field v-model="registerForm.OnBoardDate"
                                              :rules="rules.required"
                                              density="compact"
                                              variant="outlined"
                                              type="date"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">狀態</div>
                                <v-select v-model="registerForm.Status"
                                          :items="statusItems"
                                          item-text="title"
                                          item-value="value"
                                          density="compact"
                                          variant="outlined">
                                </v-select>
                            </v-col>
                            <v-col cols="12" sm="6">
                                <div class="font-weight-medium">權限</div>
                                <v-select v-model="registerForm.Permissions"
                                          :rules="rules.required"
                                          :items="permissionItems"
                                          density="compact"
                                          hide-details="auto"
                                          variant="outlined"></v-select>
                            </v-col>
                        </v-row>
                    </v-container>
                </v-form>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat" :loading="loading" @click="save">儲存</v-btn>
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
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
        add: {
            type: Object as () => UserInfo | null,
            default: null,
        },
        edit: {
            type: Object as () => UserInfo | null,
            default: null,
        },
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
    const statusItems = ref([
        { title: '啟用', value: true },
        { title: '停用', value: false }
    ]);
    const registerForm = ref<UserInfoViewModel>({
        Id: 0,
        UserName: '',
        EnglishName: '',
        IDNo: '',
        Tel: '',
        Account: '',
        Password: '',
        OnBoardDate: '',
        Permissions: '',
        Status: true,
        Title: '',
        Group: '',
        Seniority: ''
    });

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        initializeAnnualForm(newVal);
    });

    watch(() => props.edit, (newVal) => {
        initializeAnnualForm(newVal);
    });

    const initializeAnnualForm = (data: any) => {
        if (data) {
            if (data.Id === 0) {
                formTitle.value = "新增使用者";
                registerForm.value = data;
                registerForm.value.Permissions = '一般使用者'
            }
            else if (data.Id > 0) {
                formTitle.value = "編輯使用者";
                registerForm.value = data;
                registerForm.value.OnBoardDate = formatDateToString(data.OnBoardDate, { pattern: 'YYYY-MM-DD' });
            }
        }
    };

    const save = () => {
        if (props.add?.Id === 0) {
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

        const url = '/api/Main/UserInfo';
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

        const url = '/api/Main/UserInfo';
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

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
