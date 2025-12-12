<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-row>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(起)</div>
                    <v-text-field v-model="DateS"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(迄)</div>
                    <v-text-field v-model="DateE"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">使用次數(以下)</div>
                    <v-select v-model="UseCount"
                              :items="paymentItems"
                              item-title="text"
                              item-value="value"
                              density="compact"
                              variant="outlined"
                              single-line></v-select>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">關鍵字</div>
                    <v-text-field v-model="Keywords"
                                  placeholder="名字"
                                  variant="outlined"
                                  density="compact"
                                  color="secondary">
                    </v-text-field>
                </v-col>
            </v-row>
            <div class="d-flex align-center gap-2 mt-5">
                <v-btn prepend-icon="mdi-magnify" color="primary" @click="searchItem" :loading="loading">
                    查詢
                </v-btn>
                <v-btn v-permission="[59]" prepend-icon="mdi-plus" color="secondary" @click="addFieldLocation">
                    新增
                </v-btn>
                <v-btn v-permission="[62]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                    匯出
                </v-btn>

                <v-spacer></v-spacer>
                <div v-if="selected.length > 0">
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[61]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiFieldLocation(selected)">
                        刪除
                    </v-btn>
                </div>
            </div>


            <v-card class="custom-outlined-card mt-8">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="fieldLocationData"
                              item-value="Id"
                              :sort-by="[{ key: 'CreateDate', order: 'desc' }]"
                              return-object
                              show-select>
                    <template v-slot:item.Status="{ value }">
                        <v-chip :color="getColor(value)"> {{ displayNameForTableType(value.toString()) }} </v-chip>
                    </template>
                    <template v-slot:item.CreateDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <v-icon v-permission="[60]" color="primary" @click="editFieldLocation(item)">mdi-lead-pencil</v-icon>
                        <v-icon v-permission="[61]" color="primary" @click="deleteFieldLocation(item.Id)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>


        <FieldLocationEditDialog v-model="fieldLocationEditDialog.visible" @result="fieldLocationDialogResult" :add="fieldLocationEditDialog.add" :edit="fieldLocationEditDialog.edit" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type FieldLocation,type FieldLocationQueryViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { type FieldLocationEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForTableType } from '@/utils/conversionUtils';

    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import FieldLocationEditDialog from '@/components/main/system/FieldLocationEditDialog.vue';

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const actionMode = ref('');
    const selected = ref<number[]>([]);
    const loading = ref(false);
    const Keywords = ref('');
    const UseCount = ref(0);
    const DateS = ref('');
    const DateE = ref('');
    const fieldLocationData = ref<FieldLocation[] | null>([]);
    const defaultData = ref<FieldLocation>({
        Id: 0,
        Location: '',
        Status: '',
        Memo: '',
        UserInfoId: 0
    });
    const headers = ref([
        { title: '設定人', key: 'UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '外勤單位', key: 'Location', sortable: false },
        { title: '建立日期', key: 'CreateDate' },
        { title: '狀態', key: 'Status', sortable: false },
        { title: '備註', key: 'Memo' , sortable: false},
        { title: '動作', key: 'Action', sortable: false },
    ]);
    const fieldLocationEditDialog = ref<FieldLocationEditDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });


    onMounted(async () => {
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/FieldLocation';
        const param : FieldLocationQueryViewModel= {
            DateS: DateS.value,
            DateE: DateE.value,
            KeyWords: Keywords.value,
            UseCount: UseCount.value
        };

        loading.value = true;

        try {
            const response: ApiResponse<FieldLocation[]> = await get<FieldLocation[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                fieldLocationData.value = data || [];
                selected.value.length = 0;
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/FieldLocation';
        const data: DeleteViewModel = {
            Id: Id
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

    const addFieldLocation = () => {
        actionMode.value = '新增';
        fieldLocationEditDialog.value.add = Object.assign({}, defaultData.value);
        fieldLocationEditDialog.value.visible = true;
    };

    const editFieldLocation = (unit: FieldLocation) => {
        actionMode.value = '更新';
        fieldLocationEditDialog.value.edit = unit;
        fieldLocationEditDialog.value.visible = true;
    };

    const deleteFieldLocation = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiFieldLocation = (selected: FieldLocation[]) => {
        if (selected.length > 0) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = selected.map(i => i.Id);
            deleteDialog.value.visible = true;
        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const fieldLocationDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);
            await searchItem();
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const getColor = (status: boolean) => {
        if (status) return 'green'
        else return 'red'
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
