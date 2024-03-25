<template>
    <v-col cols="4">
        <div class="font-weight-bold">日期(起)</div>
        <v-text-field v-model="sDateS"
                      type="date"
                      density="compact"
                      variant="outlined"
                      clearable
                      hide-details
                      @update:modelValue="updateValue">
        </v-text-field>
    </v-col>
    <v-col cols="4">
        <div class="font-weight-bold">日期(迄)</div>
        <v-text-field v-model="sDateE"
                      type="date"
                      density="compact"
                      variant="outlined"
                      clearable
                      hide-details
                      @update:modelValue="updateValue">
        </v-text-field>
    </v-col>
    <v-col cols="4">
        <div class="font-weight-bold">員工</div>
        <v-select v-model="sUser"
                  :items="userItems"
                  item-title="text"
                  item-value="value"
                  density="compact"
                   variant="outlined"
                  hide-details
                  @update:modelValue="updateValue">
        </v-select>
    </v-col>
    <v-col cols="4" v-show="!isShow">
        <div class="font-weight-bold">快速查詢</div>
        <v-select v-model="sTimePeriord"
                  :items="timeItems"
                  item-title="text"
                  item-value="value"
                  density="compact"
                  variant="outlined"
                  hide-details
                  @update:modelValue="updateValue">
        </v-select>
    </v-col>
</template>

<script setup lang="ts">
    import { ref, watch, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type UserInfo, type UserInfoQueryViewModel } from '@/types/apiInterface';

    const props = defineProps({
        param: {
            type: String,
            required: true,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: any],
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const isShow = ref(false);
    const sDateS = ref('');
    const sDateE = ref('');
    const sUser = ref(0);
    const userItems = ref<SelectedOption[]>([]);
    const sTimePeriord = ref('全部');
    const timeItems = ref(['全部', '今日', '最近一週', '本月', '上個月', '上週']);
    const searchCondition = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
    });

    watch(() => props.param, (newVal) => {
        if (newVal) {
            isShow.value = true;
        }
    });

    onMounted(async () => {
        await getUser();

        if (props.param) {
            isShow.value = true;
            // 目前僅用在用印申請
        }
    });

    const getUser = async () => {
        const url = '/api/Main/UserInfo';
        const param:  UserInfoQueryViewModel= {
            Id: sUser.value,
            UserName:''
        };

        try {
            const response: ApiResponse<UserInfo[]> = await get<UserInfo[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.EnglishName,
                        value: item.Id,
                    }));
                    userItems.value = [{ text: '全部', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const updateValue = () => {
        searchCondition.value = {
            sDateS: sDateS.value,
            sDateE: sDateE.value,
            sUser: sUser.value,
            sTimePeriord: sTimePeriord.value
        }

        emit('result', searchCondition.value); //傳給父組件
    };
</script>

