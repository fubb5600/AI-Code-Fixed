<template>
    <v-form ref="loginFormRef" @submit.prevent="login">
        <v-row align="center" justify="center">
            <v-col cols="12" sm="10">
                <v-text-field v-model="loginForm.Account"
                              :readonly="loading"
                              :rules="rules.required"
                              label="帳號"
                              outlined
                              dense
                              class="mt-10" clearable />

                <v-text-field v-model="loginForm.Password"
                              :readonly="loading"
                              :rules="rules.required"
                              label="密碼"
                              outlined
                              dense clearable />
                <v-btn class="custom-btn mt-4 btn-sm" :loading="loading" type="submit" block>登入</v-btn>
                <br />
                <v-row>
                    <v-col cols="12">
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
    import { type LoginViewModel } from '@/types/apiInterface';
    import { type SignInViewModel } from '@/types/apiInterface';

    const router = useRouter();

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean]
    }>();

    const loginFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const loading = ref(false);
    const loginForm = ref<LoginViewModel>({
        Account: '',
        Password: '',
    });   

    const errorMessage = ref('');
    const rules = ref(RULES);

    const login = async () => {
        const valid = await loginFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;
        errorMessage.value = '';

        const url = '/api/Login';
        const data = loginForm.value;
        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 200) {
                // 登入成功，進行後續操作
                const jwtToken = response.Data;
                localStorage.setItem('jwtToken', jwtToken);
                router.push({ name: 'Home' });
            }
            else {
                // 登入失敗，顯示錯誤訊息
                errorMessage.value = response.Data ?? response.Message;
            }
        }
        catch (error: any) {
            errorMessage.value = error.message;
        }

        loading.value = false;
    };
</script>

<style>
    .custom-btn {
        background: #3F51B5;
        color: #ffff;
        font-size: medium;
        font-weight: 600;
        border-radius: 15px;
    }
</style>