-- action.lua
-- 接收多个参数，决定返回哪个动作
-- 参数约定：第一个参数是动作类型字符串，其它参数为动作参数

function decideAction(actionType, ...)
    -- actionType 举例 "Greet" 或 "Compute"
    if actionType == "Greet" then
        -- 参数1: 姓名
        local name = select(1, ...)
        return "Greet:" .. name
    elseif actionType == "Compute" then
        -- 参数1,2: 数字 a,b
        local a = tonumber(select(1, ...))
        local b = tonumber(select(2, ...))
        local sum = a + b
        return "Compute:" .. tostring(sum)
    else
        return "UnknownAction"
    end
end
