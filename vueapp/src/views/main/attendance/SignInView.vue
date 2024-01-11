<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-card class="custom-outlined-card mb-10 py-5" variant="outlined">
                <v-card-item>
                    <v-row>
                        <div class="d-flex align-items-center">
                            <v-col cols="12">
                                <v-text-field class="ml-4"
                                              v-model="keywords"
                                              label="關鍵字查詢"
                                              variant="outlined"
                                              density="compact"
                                              single-line
                                              hide-details
                                              prepend-inner-icon="mdi-magnify"
                                              color="secondary">
                                </v-text-field>
                            </v-col>
                            <v-col>
                                <v-btn color="primary" @click="searchItem">查詢</v-btn>
                            </v-col>
                            <v-col>
                                <v-btn variant="text" @click="show = !show">進階查詢</v-btn>
                            </v-col>
                        </div>
                    </v-row>


                    <v-expand-transition>
                        <div v-show="show">
                            <v-divider class="mt-10" style="border-top: 1px dashed #000;"></v-divider>

                            <v-card-item class="mt-5">
                                <v-row>
                                    <SearchCard v-model="searchCard" @result="searchResult" />

                                    <v-checkbox class="font-weight-bold mt-6 ml-1"
                                                v-model="isLateDay"
                                                color="secondary"
                                                hide-details
                                                label="遲到"></v-checkbox>
                                </v-row>
                            </v-card-item>
                        </div>
                    </v-expand-transition>
                </v-card-item>
            </v-card>

            <v-row justify="end">
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiSignIn(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>

            <v-card class="custom-outlined-card mt-5" variant="outlined">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="signInData"
                              item-value="Id"
                              :sort-by="[{ key: 'SignInDate', order: 'desc' }]"
                              return-object
                              show-select>
                    <template v-slot:item.UserInfo.EnglishName="{ value }">
                        <td>{{ value }}</td>
                    </template>
                    <template v-slot:item.SignInDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <v-icon color="primary" @click="deleteSignIn(item.Id)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>


        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { type SignIn, type SignInQueryViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import { formatDateToString } from '@/utils/momentUtils';
    import SearchCard from '@/components/SearchCard.vue'
    import DeleteDialog from '@/components/DeleteDialog.vue'


    const keywords = ref('');
    const actionMode = ref('');
    const signInData = ref<SignIn[] | null>([]);
    const isLateDay = ref(false);
    const loading = ref(false);
    const show = ref(false);
    const selected = ref([]);
    const searchCard = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
    });
    const headers = ref([
        { title: '人員', key: 'UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '登錄時間', key: 'SignInDate' },
        { title: '動作', key: 'Action', sortable: false }
    ]);
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });
    


    onMounted(async () => {
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/SignIn';
        const param: SignInQueryViewModel = {
            DateS: searchCard.value.sDateS,
            DateE: searchCard.value.sDateE,
            UserInfoId: searchCard.value.sUser,
            TimePeriod: searchCard.value.sTimePeriord,
            isLateDay: isLateDay.value,
            KeyWords: keywords.value
        };

        loading.value = true;

        try {
            const response: ApiResponse<SignIn[]> = await get<SignIn[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                signInData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/SignIn';
        const data: DeleteViewModel = {
            Id: Id,
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                await searchItem();
            }
            else {
                openErrorDialog(`${actionMode.value}失敗！`);
            }
        }
        catch (error: any) {
            openErrorDialog(error.Message);
        }
    };

    const deleteSignIn = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiSignIn = (selected: SignIn[]) => {
        if (selected.length > 0) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = selected.map(i => i.Id);
            deleteDialog.value.visible = true;
        }
    };

    const searchResult = async (condition: any) => {
        if (condition) {
            searchCard.value = condition;
        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const openSuccessDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '成功';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-check-circle-outline',
            color: 'success',
        };
    }

    const openErrorDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '失敗';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-alert-circle-outline',
            color: 'error',
        };
    }
</script>
