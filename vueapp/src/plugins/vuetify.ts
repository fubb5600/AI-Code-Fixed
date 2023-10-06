import 'vuetify/styles'
import { createVuetify } from 'vuetify'
import type { ThemeDefinition } from "vuetify";
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'

const Lighttheme: ThemeDefinition = {
    variables: {},
    colors: {
        primary: "#F57C00",
        info: "#f7f7f7",
        success: "#05b187",
        accent: "#fc4b6c",
        warning: "#fec90f",
        error: "#fc4b6c",
        secondary: "#F54748",
    },
};

const vuetify = createVuetify({
    components,
    directives,
    theme: {
        themes: {
            light: Lighttheme,
        },
    },
    defaults: {
        VBtn: {
            color: "secondary",
            rounded: "md",
            flat: true,
            fontWeight: "400",
            letterSpacing: "0",
        },
        VCard: {
            flat: true,
            elevation: 10,
        },
    },
})

export default vuetify;