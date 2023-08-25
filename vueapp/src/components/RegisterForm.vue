<template>
    <v-form ref="registerFormRef" @submit.prevent="register" autocomplete="false">
        <v-row align="center" justify="center">
            <v-col cols="12" sm="8">
                <v-row>
                    <v-col cols="12" sm="6">
                        <v-text-field v-model="registerForm.Firstname"
                                      :readonly="loading"
                                      :rules="rules.required"
                                      label="姓"
                                      outlined dense
                                      class="mt-4" clearable />
                    </v-col>
                    <v-col cols="12" sm="6">
                        <v-text-field v-model="registerForm.Lastname"
                                      :readonly="loading"
                                      :rules="rules.required"
                                      label="名字"
                                      outlined dense
                                      class="mt-4" clearable />
                    </v-col>
                </v-row>
                <v-text-field v-model="registerForm.Email"
                              :readonly="loading"
                              label="Email"
                              outlined dense clearable />
                <v-text-field v-model="registerForm.Account"
                              :readonly="loading"
                              :rules="rules.required"
                              label="帳號"
                              outlined dense clearable />
                <v-text-field v-model="registerForm.Password"
                              :readonly="loading"
                              :rules="rules.required"
                              label="密碼"
                              outlined dense clearable />
                <v-text-field v-model="registerForm.NewPassword"
                              :readonly="loading"
                              :rules="rules.required"
                              label="再次輸入密碼"
                              outlined dense clearable />

                <v-btn :loading="loading" type="submit" color="primary" size="large" block>送出</v-btn>
                <br />
                <v-row>
                    <v-col cols="12" >
                        <v-alert v-if="errorMessage" type="error" class="text-center">{{ errorMessage }}</v-alert>
                    </v-col>
                </v-row>
            </v-col>
        </v-row>
        <br />
    </v-form>
</template>


<script setup lang="ts">
    import { ref, defineProps, defineEmits } from 'vue';
    import { useRouter } from 'vue-router';
    import { post, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';

    const router = useRouter();

    interface RegisterViewModel {
        Firstname: string,
        Lastname: string,
        Email: string,
        Account: string,
        Password: string,
        NewPassword:string
    }; //需跟後臺viewmodel同名

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean]
    }>();

    const registerFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const loading = ref(false);
    const registerForm = ref({
        Firstname: '',
        Lastname: '',
        Email: '',
        Account: '',
        Password: '',
        NewPassword: ''
    } as RegisterViewModel);
    const errorMessage = ref('');
    const rules = ref(RULES);

    const register = async () => {
        const valid = await registerFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;
        errorMessage.value = '';

        const url = '/api/Register';
        const data = registerForm.value;
        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 200) {
                // 註冊成功，回到登入頁面
                console.log(response.Data);
                router.push({ name: 'LoginForm' });
            }
            else {
                // 註冊失敗，顯示錯誤訊息
                errorMessage.value = response.Data ?? response.Message;
            }
        }
        catch (error: any) {
            errorMessage.value = error.message;
        }

        loading.value = false;
    };
</script>